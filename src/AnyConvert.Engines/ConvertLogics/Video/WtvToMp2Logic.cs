using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MP2.</summary>
public sealed class WtvToMp2Logic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MP2";
}
