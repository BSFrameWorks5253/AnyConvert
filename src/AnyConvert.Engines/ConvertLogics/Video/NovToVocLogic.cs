using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → VOC.</summary>
public sealed class NovToVocLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to VOC";
}
