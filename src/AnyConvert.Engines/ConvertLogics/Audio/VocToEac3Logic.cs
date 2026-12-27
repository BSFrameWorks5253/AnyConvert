using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → E-AC3.</summary>
public sealed class VocToEac3Logic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to E-AC3";
}
