using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → XBM.</summary>
public sealed class PcxToXbmLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to XBM";
}
