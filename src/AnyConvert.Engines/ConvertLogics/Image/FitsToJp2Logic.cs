using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → JPEG 2000.</summary>
public sealed class FitsToJp2Logic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to JPEG 2000";
}
