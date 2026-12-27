using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → VOC.</summary>
public sealed class Mp2ToVocLogic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to VOC";
}
