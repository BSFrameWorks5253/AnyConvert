using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → WMA.</summary>
public sealed class VobToWmaLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to WMA";
}
