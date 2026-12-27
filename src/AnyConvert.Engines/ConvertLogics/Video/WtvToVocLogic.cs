using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → VOC.</summary>
public sealed class WtvToVocLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to VOC";
}
