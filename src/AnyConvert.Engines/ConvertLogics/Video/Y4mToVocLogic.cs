using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → VOC.</summary>
public sealed class Y4mToVocLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to VOC";
}
