using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → QOI.</summary>
public sealed class AvifToQoiLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to QOI";
}
