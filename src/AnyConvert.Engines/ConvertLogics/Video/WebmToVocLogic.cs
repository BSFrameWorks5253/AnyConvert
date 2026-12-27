using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → VOC.</summary>
public sealed class WebmToVocLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to VOC";
}
