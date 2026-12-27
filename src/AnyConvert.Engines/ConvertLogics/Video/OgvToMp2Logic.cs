using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MP2.</summary>
public sealed class OgvToMp2Logic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MP2";
}
