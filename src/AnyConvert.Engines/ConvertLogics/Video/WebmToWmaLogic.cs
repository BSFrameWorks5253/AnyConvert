using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → WMA.</summary>
public sealed class WebmToWmaLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to WMA";
}
