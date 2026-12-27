using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → VOC.</summary>
public sealed class IfoToVocLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to VOC";
}
