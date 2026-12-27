using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → AC3.</summary>
public sealed class VocToAc3Logic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to AC3";
}
