using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → MP2.</summary>
public sealed class NutToMp2Logic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to MP2";
}
