using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → VOC.</summary>
public sealed class MovToVocLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to VOC";
}
