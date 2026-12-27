using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → MP2.</summary>
public sealed class VocToMp2Logic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to MP2";
}
