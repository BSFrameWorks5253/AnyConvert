using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → FLV.</summary>
public sealed class WebmToFlvLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to FLV";
}
