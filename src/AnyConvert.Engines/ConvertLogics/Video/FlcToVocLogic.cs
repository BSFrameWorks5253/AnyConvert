using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → VOC.</summary>
public sealed class FlcToVocLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to VOC";
}
