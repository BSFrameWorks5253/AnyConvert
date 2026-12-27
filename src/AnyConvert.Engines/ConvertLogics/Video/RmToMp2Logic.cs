using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → MP2.</summary>
public sealed class RmToMp2Logic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to MP2";
}
