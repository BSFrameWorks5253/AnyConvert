using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → AAC.</summary>
public sealed class WebmToAacLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to AAC";
}
