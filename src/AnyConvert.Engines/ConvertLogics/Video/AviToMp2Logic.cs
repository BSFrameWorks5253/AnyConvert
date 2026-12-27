using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MP2.</summary>
public sealed class AviToMp2Logic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MP2";
}
