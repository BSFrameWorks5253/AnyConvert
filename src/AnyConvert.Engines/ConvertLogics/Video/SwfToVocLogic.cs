using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → VOC.</summary>
public sealed class SwfToVocLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to VOC";
}
