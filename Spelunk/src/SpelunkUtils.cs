namespace Spelunk;

public static class SpelunkUtils
{
    public static string GetHLSLPath(string shaderName) =>
      $"Content/Shaders/HLSL/{shaderName}.hlsl";
}
