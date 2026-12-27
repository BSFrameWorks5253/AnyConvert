using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → JPEG 2000.</summary>
public sealed class HeicToJp2Logic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to JPEG 2000";
}
