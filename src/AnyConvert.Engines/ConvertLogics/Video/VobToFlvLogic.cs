using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → FLV.</summary>
public sealed class VobToFlvLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to FLV";
}
