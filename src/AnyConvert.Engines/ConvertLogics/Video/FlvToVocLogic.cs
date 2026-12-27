using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → VOC.</summary>
public sealed class FlvToVocLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to VOC";
}
