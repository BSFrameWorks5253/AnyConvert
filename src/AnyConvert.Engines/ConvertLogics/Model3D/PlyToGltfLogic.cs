using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for PLY → glTF.</summary>
public sealed class PlyToGltfLogic : ConversionPairLogicBase
{
    public override string From => "ply";
    public override string To => "gltf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "PLY to glTF";
}
