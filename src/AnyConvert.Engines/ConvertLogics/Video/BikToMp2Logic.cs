using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MP2.</summary>
public sealed class BikToMp2Logic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MP2";
}
