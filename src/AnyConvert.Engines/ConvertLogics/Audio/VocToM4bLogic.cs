using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → M4B.</summary>
public sealed class VocToM4bLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to M4B";
}
