using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Studiomdl data (SMD) → 3MF.</summary>
public sealed class SmdToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "smd";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Studiomdl data (SMD) to 3MF";
}
