using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → JPEG 2000.</summary>
public sealed class MngToJp2Logic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to JPEG 2000";
}
