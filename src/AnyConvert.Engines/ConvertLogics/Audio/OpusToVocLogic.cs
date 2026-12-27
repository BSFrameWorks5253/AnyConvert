using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → VOC.</summary>
public sealed class OpusToVocLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to VOC";
}
