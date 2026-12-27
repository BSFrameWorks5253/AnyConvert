using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → VOB.</summary>
public sealed class WebmToVobLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to VOB";
}
