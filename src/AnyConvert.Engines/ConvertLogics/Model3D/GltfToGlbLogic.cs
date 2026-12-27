using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for glTF → GLB.</summary>
public sealed class GltfToGlbLogic : ConversionPairLogicBase
{
    public override string From => "gltf";
    public override string To => "glb";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "glTF to GLB";
}
