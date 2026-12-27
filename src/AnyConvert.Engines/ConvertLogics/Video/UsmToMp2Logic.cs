using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MP2.</summary>
public sealed class UsmToMp2Logic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MP2";
}
