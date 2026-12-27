using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → WEBA.</summary>
public sealed class VocToWebaLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to WEBA";
}
