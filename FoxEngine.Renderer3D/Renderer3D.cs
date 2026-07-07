using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Diagnostics;

namespace FoxEngine.Renderer3D;

public sealed class Renderer3D : IRenderer3D, IDisposable
{
    private readonly Renderer3DResourceRegistry resources = new();
    private readonly Camera3DRegistry cameras = new();
    private readonly List<RenderCommand3D> commands = new();
    private readonly IEngineLogger logger;
    private IGraphicsDevice3D? device;
    private Render3DBeginInfo beginInfo;
    private Camera3D? activeCamera;
    private bool isDrawing;
    private ulong submissionIndex;
    private Renderer3DStats stats;
    private ShaderHandle defaultShader;
    private TextureHandle whiteTexture;
    private MaterialHandle errorMaterial;

    public Renderer3D(IEngineLogger logger)
    {
        this.logger = logger;
    }

    public CapabilityId CapabilityId => Capabilities.Renderer3D;

    internal void Initialize(IGraphicsDevice3D graphicsDevice)
    {
        device = graphicsDevice;
        defaultShader = CreateShader("BuiltIn/MeshLit", BuiltInShaderSource.MeshLit);
        whiteTexture = CreateTexture2D(1, 1, [255, 255, 255, 255]);
        errorMaterial = CreateMaterial(defaultShader, new Color(1.0f, 0.0f, 1.0f, 1.0f), whiteTexture);
        logger.Log(EngineLogLevel.Info, "Renderer3D initialized with GDI software backend.");
    }

    public Camera3DHandle CreatePerspectiveCamera(Vec3 position, Quat rotation, float verticalFovDegrees, float aspectRatio, float nearPlane, float farPlane)
    {
        return cameras.CreatePerspective(position, rotation, verticalFovDegrees, aspectRatio, nearPlane, farPlane);
    }

    public void SetCameraTransform(Camera3DHandle camera, in Transform3D transform)
    {
        if (cameras.TryGet(camera, out Camera3D? c))
            c.Transform = transform;
    }

    public void SetCameraPerspective(Camera3DHandle camera, float verticalFovDegrees, float aspectRatio, float nearPlane, float farPlane)
    {
        if (!cameras.TryGet(camera, out Camera3D? c))
            return;
        c.VerticalFovDegrees = verticalFovDegrees;
        c.AspectRatio = aspectRatio;
        c.NearPlane = nearPlane;
        c.FarPlane = farPlane;
    }

    public MeshHandle CreateMesh(ReadOnlySpan<Vertex3D> vertices, ReadOnlySpan<uint> indices)
    {
        Vertex3D[] vertexArray = vertices.ToArray();
        return resources.CreateMesh(new Mesh3D
        {
            Vertices = vertexArray,
            Indices = indices.ToArray(),
            Bounds = MeshBuilder3D.CalculateBounds(vertexArray)
        });
    }

    public MeshHandle CreateCubeMesh()
    {
        (Vertex3D[] vertices, uint[] indices) = PrimitiveMeshes.Cube();
        return CreateMesh(vertices, indices);
    }

    public MeshHandle CreatePlaneMesh()
    {
        (Vertex3D[] vertices, uint[] indices) = PrimitiveMeshes.Plane();
        return CreateMesh(vertices, indices);
    }

    public TextureHandle CreateTexture2D(int width, int height, ReadOnlySpan<byte> rgba32Data)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Texture dimensions must be greater than zero.");
        if (rgba32Data.Length != width * height * 4)
            throw new ArgumentException("Texture data must be RGBA32.", nameof(rgba32Data));
        return resources.CreateTexture(new Texture3DResource { Width = width, Height = height, Rgba = rgba32Data.ToArray() });
    }

    public TextureHandle CreateCheckerTexture(int width = 64, int height = 64, int cellSize = 8)
    {
        byte[] data = new byte[width * height * 4];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            bool bright = ((x / cellSize) + (y / cellSize)) % 2 == 0;
            int i = ((y * width) + x) * 4;
            data[i] = bright ? (byte)240 : (byte)40;
            data[i + 1] = bright ? (byte)240 : (byte)90;
            data[i + 2] = bright ? (byte)240 : (byte)180;
            data[i + 3] = 255;
        }
        return CreateTexture2D(width, height, data);
    }

    public ShaderHandle CreateShader(string name, string hlslSource)
    {
        return resources.CreateShader(new Shader3D { Name = name, HlslSource = hlslSource });
    }

    public MaterialHandle CreateMaterial(ShaderHandle shader, Color baseColor, TextureHandle mainTexture)
    {
        return resources.CreateMaterial(new Material3D
        {
            Shader = shader.IsValid ? shader : defaultShader,
            BaseColor = baseColor.a == 0.0f ? Color.White : baseColor,
            MainTexture = mainTexture.IsValid ? mainTexture : whiteTexture
        });
    }

    public void SetMaterialColor(MaterialHandle material, Color color)
    {
        if (resources.TryGetMaterial(material, out Material3D? m))
            m.BaseColor = color;
    }

    public void SetMaterialTexture(MaterialHandle material, TextureHandle texture)
    {
        if (resources.TryGetMaterial(material, out Material3D? m))
            m.MainTexture = texture;
    }

    public void Begin(in Render3DBeginInfo beginInfo)
    {
        if (isDrawing)
            throw new InvalidOperationException("Renderer3D.Begin was called while already drawing.");
        if (device is null)
            throw new InvalidOperationException("Renderer3D has not been initialized.");
        if (!cameras.TryGet(beginInfo.Camera, out activeCamera))
            throw new ArgumentException("Invalid 3D camera handle.", nameof(beginInfo));

        this.beginInfo = beginInfo;
        int width = System.Math.Max(1, (int)beginInfo.ViewSize.x);
        int height = System.Math.Max(1, (int)beginInfo.ViewSize.y);
        if (device.Width != width || device.Height != height)
            device.Resize(width, height);
        activeCamera.AspectRatio = width / (float)height;
        commands.Clear();
        submissionIndex = 0;
        isDrawing = true;
        stats = default;
        device.BeginFrame(beginInfo.ClearColor, beginInfo.ClearTarget, beginInfo.ClearDepth);
    }

    public void DrawMesh(MeshHandle mesh, MaterialHandle material, in Transform3D transform, in DrawMeshOptions options)
    {
        EnsureDrawing();
        commands.Add(new RenderCommand3D
        {
            Mesh = mesh,
            Material = material.IsValid ? material : errorMaterial,
            Transform = transform,
            Options = options,
            SubmissionIndex = submissionIndex++
        });
    }

    public void End()
    {
        EnsureDrawing();
        if (device is null || activeCamera is null)
            return;

        int visible = 0;
        int culled = 0;
        int drawCalls = 0;
        int vertexCount = 0;
        int indexCount = 0;
        HashSet<MaterialHandle> materials = [];
        HashSet<ShaderHandle> shaders = [];

        foreach (RenderCommand3D command in commands.OrderBy(c => c.Options.Layer).ThenBy(c => c.Material.Id).ThenBy(c => c.Mesh.Id).ThenBy(c => c.SubmissionIndex))
        {
            if (!resources.TryGetMesh(command.Mesh, out Mesh3D? mesh))
            {
                culled++;
                continue;
            }
            Material3D material = ResolveMaterial(command.Material);
            resources.TryGetTexture(material.MainTexture, out Texture3DResource? texture);
            visible++;
            drawCalls++;
            vertexCount += mesh.Vertices.Length;
            indexCount += mesh.Indices.Length;
            materials.Add(command.Material);
            shaders.Add(material.Shader);
            DrawMeshInternal(mesh, material, texture, command.Transform, activeCamera, command.Options);
        }

        device.EndFrame();
        device.Present();
        stats = new Renderer3DStats
        {
            SubmittedMeshes = commands.Count,
            VisibleMeshes = visible,
            CulledMeshes = culled,
            DrawCalls = drawCalls,
            Batches = materials.Count,
            MaterialSwitches = materials.Count,
            ShaderSwitches = shaders.Count,
            VertexCount = vertexCount,
            IndexCount = indexCount
        };
        isDrawing = false;
    }

    public Renderer3DStats GetStats() => stats;

    public void Dispose()
    {
        device?.Dispose();
    }

    private Material3D ResolveMaterial(MaterialHandle material)
    {
        if (resources.TryGetMaterial(material, out Material3D? resolved))
            return resolved;

        if (resources.TryGetMaterial(errorMaterial, out resolved))
            return resolved;

        return new Material3D { Shader = defaultShader, BaseColor = Color.Red, MainTexture = whiteTexture };
    }

    private void DrawMeshInternal(Mesh3D mesh, Material3D material, Texture3DResource? texture, Transform3D transform, Camera3D camera, DrawMeshOptions options)
    {
        for (int i = 0; i + 2 < mesh.Indices.Length; i += 3)
        {
            Vertex3D va = mesh.Vertices[(int)mesh.Indices[i]];
            Vertex3D vb = mesh.Vertices[(int)mesh.Indices[i + 1]];
            Vertex3D vc = mesh.Vertices[(int)mesh.Indices[i + 2]];
            if (!Project(va, transform, camera, out RasterVertex3D a) ||
                !Project(vb, transform, camera, out RasterVertex3D b) ||
                !Project(vc, transform, camera, out RasterVertex3D c))
                continue;

            if (options.CullMode == CullMode.Back)
            {
                float area = ((b.Screen.x - a.Screen.x) * (c.Screen.y - a.Screen.y)) - ((b.Screen.y - a.Screen.y) * (c.Screen.x - a.Screen.x));
                if (area < 0.0f)
                    continue;
            }

            device!.DrawTriangle(a, b, c, material.BaseColor, texture);
        }
    }

    private bool Project(Vertex3D vertex, Transform3D transform, Camera3D camera, out RasterVertex3D raster)
    {
        Vec3 world = transform.TransformPoint(vertex.Position);
        Vec3 relative = world - camera.Transform.pos;
        Vec3 view = camera.Transform.rot.Inverse * relative;
        if (view.z <= camera.NearPlane || view.z >= camera.FarPlane)
        {
            raster = default;
            return false;
        }

        float f = 1.0f / MathF.Tan(camera.VerticalFovDegrees * (MathF.PI / 180.0f) * 0.5f);
        float ndcX = (view.x * f / camera.AspectRatio) / view.z;
        float ndcY = (view.y * f) / view.z;
        Vec2 viewSize = beginInfo.ViewSize;
        Vec3 normal = transform.rot * vertex.Normal;
        Vec3 lightDirection = new Vec3(-0.35f, -0.75f, -0.55f).Normalized;
        float light = System.Math.Clamp(0.25f + (System.Math.Max(0.0f, Vec3.Dot(normal.Normalized, -lightDirection)) * 0.85f), 0.0f, 1.0f);
        raster = new RasterVertex3D
        {
            Screen = new Vec3((ndcX * 0.5f + 0.5f) * viewSize.x, (-ndcY * 0.5f + 0.5f) * viewSize.y, view.z),
            TexCoord = vertex.TexCoord,
            Color = vertex.Color.a == 0.0f ? Color.White : vertex.Color,
            Light = light
        };
        return true;
    }

    private void EnsureDrawing()
    {
        if (!isDrawing)
            throw new InvalidOperationException("Renderer3D draw calls require Begin before End.");
    }
}
