using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → VOC.</summary>
public sealed class TsToVocLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to VOC";
}
