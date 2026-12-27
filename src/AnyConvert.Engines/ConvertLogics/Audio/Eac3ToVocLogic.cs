using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → VOC.</summary>
public sealed class Eac3ToVocLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to VOC";
}
