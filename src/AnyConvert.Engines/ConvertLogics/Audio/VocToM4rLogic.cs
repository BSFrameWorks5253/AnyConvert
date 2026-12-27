using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → M4R.</summary>
public sealed class VocToM4rLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to M4R";
}
