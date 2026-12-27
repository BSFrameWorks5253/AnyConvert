using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → XPM.</summary>
public sealed class DpxToXpmLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to XPM";
}
