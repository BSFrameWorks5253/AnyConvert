using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → VOC.</summary>
public sealed class CavsToVocLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to VOC";
}
