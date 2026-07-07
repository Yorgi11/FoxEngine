namespace FoxEngine.Renderer3D;

internal static class PrimitiveMeshes
{
    public static (Vertex3D[] vertices, uint[] indices) Cube()
    {
        Color white = Color.White;
        Vertex3D[] v =
        [
            V(-1,-1,-1, 0,0,-1, 0,1), V( 1,-1,-1, 0,0,-1, 1,1), V( 1, 1,-1, 0,0,-1, 1,0), V(-1, 1,-1, 0,0,-1, 0,0),
            V(-1,-1, 1, 0,0, 1, 0,1), V( 1,-1, 1, 0,0, 1, 1,1), V( 1, 1, 1, 0,0, 1, 1,0), V(-1, 1, 1, 0,0, 1, 0,0),
            V(-1,-1,-1,-1,0, 0, 0,1), V(-1, 1,-1,-1,0, 0, 1,1), V(-1, 1, 1,-1,0, 0, 1,0), V(-1,-1, 1,-1,0, 0, 0,0),
            V( 1,-1,-1, 1,0, 0, 0,1), V( 1, 1,-1, 1,0, 0, 1,1), V( 1, 1, 1, 1,0, 0, 1,0), V( 1,-1, 1, 1,0, 0, 0,0),
            V(-1, 1,-1, 0,1, 0, 0,1), V( 1, 1,-1, 0,1, 0, 1,1), V( 1, 1, 1, 0,1, 0, 1,0), V(-1, 1, 1, 0,1, 0, 0,0),
            V(-1,-1,-1, 0,-1,0, 0,1), V( 1,-1,-1, 0,-1,0, 1,1), V( 1,-1, 1, 0,-1,0, 1,0), V(-1,-1, 1, 0,-1,0, 0,0)
        ];

        uint[] i =
        [
            0,1,2, 0,2,3, 4,6,5, 4,7,6,
            8,9,10, 8,10,11, 12,14,13, 12,15,14,
            16,17,18, 16,18,19, 20,22,21, 20,23,22
        ];
        return (v, i);

        Vertex3D V(float x, float y, float z, float nx, float ny, float nz, float u, float vv) => new()
        {
            Position = new Vec3(x, y, z),
            Normal = new Vec3(nx, ny, nz),
            TexCoord = new Vec2(u, vv),
            Color = white
        };
    }

    public static (Vertex3D[] vertices, uint[] indices) Plane()
    {
        Vertex3D[] vertices =
        [
            new() { Position = new Vec3(-1, 0, -1), Normal = Vec3.Up, TexCoord = new Vec2(0, 1), Color = Color.White },
            new() { Position = new Vec3( 1, 0, -1), Normal = Vec3.Up, TexCoord = new Vec2(1, 1), Color = Color.White },
            new() { Position = new Vec3( 1, 0,  1), Normal = Vec3.Up, TexCoord = new Vec2(1, 0), Color = Color.White },
            new() { Position = new Vec3(-1, 0,  1), Normal = Vec3.Up, TexCoord = new Vec2(0, 0), Color = Color.White }
        ];
        uint[] indices = [0, 1, 2, 0, 2, 3];
        return (vertices, indices);
    }
}
