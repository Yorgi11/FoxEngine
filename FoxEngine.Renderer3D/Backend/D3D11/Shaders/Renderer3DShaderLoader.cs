namespace FoxEngine.Renderer3D;

internal static class BuiltInShaderSource
{
    public const string MeshUnlit = """
    cbuffer FrameConstants : register(b0) { float4x4 ViewProjection; };
    cbuffer ObjectConstants : register(b1) { float4x4 Model; };
    cbuffer MaterialConstants : register(b2) { float4 BaseColor; int HasMainTexture; };
    Texture2D MainTexture : register(t0);
    SamplerState MainSampler : register(s0);
    struct VSIn { float3 Position : POSITION; float3 Normal : NORMAL; float2 TexCoord : TEXCOORD0; float4 Color : COLOR0; };
    struct PSIn { float4 Position : SV_POSITION; float2 TexCoord : TEXCOORD0; float4 Color : COLOR0; };
    PSIn VSMain(VSIn input) { PSIn output; output.Position = mul(mul(float4(input.Position, 1), Model), ViewProjection); output.TexCoord = input.TexCoord; output.Color = input.Color; return output; }
    float4 PSMain(PSIn input) : SV_TARGET { return BaseColor * input.Color * (HasMainTexture != 0 ? MainTexture.Sample(MainSampler, input.TexCoord) : 1); }
    """;

    public const string MeshLit = """
    cbuffer FrameConstants : register(b0) { float4x4 ViewProjection; float3 CameraPosition; float Time; };
    cbuffer ObjectConstants : register(b1) { float4x4 Model; };
    cbuffer MaterialConstants : register(b2) { float4 BaseColor; int HasMainTexture; };
    cbuffer LightConstants : register(b3) { float3 DirectionalLightDirection; float DirectionalLightIntensity; float4 DirectionalLightColor; float4 AmbientColor; };
    Texture2D MainTexture : register(t0);
    SamplerState MainSampler : register(s0);
    struct VSIn { float3 Position : POSITION; float3 Normal : NORMAL; float2 TexCoord : TEXCOORD0; float4 Color : COLOR0; };
    struct PSIn { float4 Position : SV_POSITION; float3 Normal : NORMAL; float2 TexCoord : TEXCOORD0; float4 Color : COLOR0; };
    PSIn VSMain(VSIn input) { PSIn output; output.Position = mul(mul(float4(input.Position, 1), Model), ViewProjection); output.Normal = input.Normal; output.TexCoord = input.TexCoord; output.Color = input.Color; return output; }
    float4 PSMain(PSIn input) : SV_TARGET { float ndotl = saturate(dot(normalize(input.Normal), -normalize(DirectionalLightDirection))); float4 lit = AmbientColor + DirectionalLightColor * ndotl * DirectionalLightIntensity; return BaseColor * input.Color * lit * (HasMainTexture != 0 ? MainTexture.Sample(MainSampler, input.TexCoord) : 1); }
    """;
}
