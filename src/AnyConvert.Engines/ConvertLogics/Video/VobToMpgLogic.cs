using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → MPEG.</summary>
public sealed class VobToMpgLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to MPEG";
}
