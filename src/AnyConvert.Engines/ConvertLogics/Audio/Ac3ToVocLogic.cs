using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → VOC.</summary>
public sealed class Ac3ToVocLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to VOC";
}
