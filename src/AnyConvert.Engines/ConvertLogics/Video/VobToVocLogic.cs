using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → VOC.</summary>
public sealed class VobToVocLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to VOC";
}
