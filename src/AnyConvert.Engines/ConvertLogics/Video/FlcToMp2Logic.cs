using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MP2.</summary>
public sealed class FlcToMp2Logic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MP2";
}
