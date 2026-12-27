using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → AIFF.</summary>
public sealed class VocToAiffLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to AIFF";
}
