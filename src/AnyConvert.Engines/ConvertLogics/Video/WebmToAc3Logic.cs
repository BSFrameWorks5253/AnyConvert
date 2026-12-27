using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → AC3.</summary>
public sealed class WebmToAc3Logic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to AC3";
}
