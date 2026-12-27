using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MPEG.</summary>
public sealed class WtvToMpgLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MPEG";
}
