using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → SGI.</summary>
public sealed class IcnsToSgiLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to SGI";
}
