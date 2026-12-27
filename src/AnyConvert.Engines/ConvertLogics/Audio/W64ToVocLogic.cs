using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → VOC.</summary>
public sealed class W64ToVocLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to VOC";
}
