using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → VOC.</summary>
public sealed class RmToVocLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to VOC";
}
