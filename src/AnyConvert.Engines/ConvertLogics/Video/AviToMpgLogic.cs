using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MPEG.</summary>
public sealed class AviToMpgLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MPEG";
}
