using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → VOC.</summary>
public sealed class NutToVocLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to VOC";
}
