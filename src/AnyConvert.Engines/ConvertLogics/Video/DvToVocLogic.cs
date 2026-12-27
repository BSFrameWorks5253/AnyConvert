using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → VOC.</summary>
public sealed class DvToVocLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to VOC";
}
