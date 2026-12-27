using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for 3DS → Studiomdl data (SMD).</summary>
public sealed class ThreedsToSmdLogic : ConversionPairLogicBase
{
    public override string From => "3ds";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "3DS to Studiomdl data (SMD)";
}
