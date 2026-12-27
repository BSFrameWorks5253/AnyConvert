using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → JPEG 2000.</summary>
public sealed class PcdToJp2Logic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to JPEG 2000";
}
