using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → JPEG 2000.</summary>
public sealed class IcoToJp2Logic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to JPEG 2000";
}
