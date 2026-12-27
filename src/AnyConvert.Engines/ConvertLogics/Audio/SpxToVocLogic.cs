using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → VOC.</summary>
public sealed class SpxToVocLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to VOC";
}
