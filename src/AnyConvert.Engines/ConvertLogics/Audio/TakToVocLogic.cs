using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → VOC.</summary>
public sealed class TakToVocLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to VOC";
}
