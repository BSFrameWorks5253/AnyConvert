using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → TTA.</summary>
public sealed class VocToTtaLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to TTA";
}
