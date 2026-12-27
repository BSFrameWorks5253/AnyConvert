using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → QOI.</summary>
public sealed class TiffToQoiLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to QOI";
}
