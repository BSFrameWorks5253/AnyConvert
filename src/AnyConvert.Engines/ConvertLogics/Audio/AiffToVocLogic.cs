using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → VOC.</summary>
public sealed class AiffToVocLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to VOC";
}
