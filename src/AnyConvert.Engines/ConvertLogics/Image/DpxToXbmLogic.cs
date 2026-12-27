using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → XBM.</summary>
public sealed class DpxToXbmLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to XBM";
}
