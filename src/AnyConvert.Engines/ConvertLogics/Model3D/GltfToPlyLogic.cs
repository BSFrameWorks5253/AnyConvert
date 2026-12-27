using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for glTF → PLY.</summary>
public sealed class GltfToPlyLogic : ConversionPairLogicBase
{
    public override string From => "gltf";
    public override string To => "ply";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "glTF to PLY";
}
