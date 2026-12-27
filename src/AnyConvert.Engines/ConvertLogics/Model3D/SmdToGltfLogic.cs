using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Studiomdl data (SMD) → glTF.</summary>
public sealed class SmdToGltfLogic : ConversionPairLogicBase
{
    public override string From => "smd";
    public override string To => "gltf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Studiomdl data (SMD) to glTF";
}
