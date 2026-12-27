using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → MKV.</summary>
public sealed class VobToMkvLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to MKV";
}
