using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → WMV.</summary>
public sealed class WebmToWmvLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to WMV";
}
