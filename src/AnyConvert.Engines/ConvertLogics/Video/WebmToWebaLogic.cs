using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → WEBA.</summary>
public sealed class WebmToWebaLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to WEBA";
}
