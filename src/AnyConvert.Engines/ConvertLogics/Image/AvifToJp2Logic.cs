using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → JPEG 2000.</summary>
public sealed class AvifToJp2Logic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to JPEG 2000";
}
