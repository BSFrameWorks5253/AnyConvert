using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → VOC.</summary>
public sealed class AviToVocLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to VOC";
}
