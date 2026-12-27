using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → VOC.</summary>
public sealed class MpgToVocLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to VOC";
}
