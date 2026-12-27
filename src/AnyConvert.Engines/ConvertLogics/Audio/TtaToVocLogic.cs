using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → VOC.</summary>
public sealed class TtaToVocLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to VOC";
}
