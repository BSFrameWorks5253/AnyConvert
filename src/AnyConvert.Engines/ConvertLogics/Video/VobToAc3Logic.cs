using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → AC3.</summary>
public sealed class VobToAc3Logic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to AC3";
}
