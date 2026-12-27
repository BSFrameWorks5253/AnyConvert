using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for GLB → glTF.</summary>
public sealed class GlbToGltfLogic : ConversionPairLogicBase
{
    public override string From => "glb";
    public override string To => "gltf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "GLB to glTF";
}
