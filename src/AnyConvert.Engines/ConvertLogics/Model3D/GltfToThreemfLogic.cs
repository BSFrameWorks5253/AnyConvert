using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for glTF → 3MF.</summary>
public sealed class GltfToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "gltf";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "glTF to 3MF";
}
