using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → WMV.</summary>
public sealed class VobToWmvLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to WMV";
}
