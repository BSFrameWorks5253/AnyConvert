using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → VOC.</summary>
public sealed class WebaToVocLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to VOC";
}
