using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → XPM.</summary>
public sealed class IcnsToXpmLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to XPM";
}
