using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → MP2.</summary>
public sealed class ThreegpToMp2Logic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to MP2";
}
