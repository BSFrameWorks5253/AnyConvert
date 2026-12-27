using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → WEBM.</summary>
public sealed class WmvToWebmLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to WEBM";
}
