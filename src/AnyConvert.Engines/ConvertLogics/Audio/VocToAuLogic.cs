using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → AU.</summary>
public sealed class VocToAuLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to AU";
}
