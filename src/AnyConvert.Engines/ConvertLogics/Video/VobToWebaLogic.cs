using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → WEBA.</summary>
public sealed class VobToWebaLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to WEBA";
}
