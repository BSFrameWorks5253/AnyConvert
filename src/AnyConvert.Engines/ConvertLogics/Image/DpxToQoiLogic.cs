using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → QOI.</summary>
public sealed class DpxToQoiLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to QOI";
}
