using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → JPEG 2000.</summary>
public sealed class DdsToJp2Logic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to JPEG 2000";
}
