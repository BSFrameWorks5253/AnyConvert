using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → MKV.</summary>
public sealed class WebmToMkvLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to MKV";
}
