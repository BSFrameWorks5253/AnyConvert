using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → JPEG 2000.</summary>
public sealed class CurToJp2Logic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to JPEG 2000";
}
