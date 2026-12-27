using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → XPM.</summary>
public sealed class PcxToXpmLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to XPM";
}
