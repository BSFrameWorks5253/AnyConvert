using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → MP2.</summary>
public sealed class WebmToMp2Logic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to MP2";
}
