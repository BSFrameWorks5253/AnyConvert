using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → WEBM.</summary>
public sealed class VobToWebmLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to WEBM";
}
