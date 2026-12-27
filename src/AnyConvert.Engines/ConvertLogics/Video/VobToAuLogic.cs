using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → AU.</summary>
public sealed class VobToAuLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to AU";
}
