using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → QOI.</summary>
public sealed class FitsToQoiLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to QOI";
}
