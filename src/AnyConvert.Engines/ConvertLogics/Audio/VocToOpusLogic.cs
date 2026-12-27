using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → OPUS.</summary>
public sealed class VocToOpusLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to OPUS";
}
