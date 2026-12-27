using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → AAC.</summary>
public sealed class VocToAacLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to AAC";
}
