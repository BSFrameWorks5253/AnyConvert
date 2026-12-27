using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → QOI.</summary>
public sealed class PcxToQoiLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to QOI";
}
