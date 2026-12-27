using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → MKA.</summary>
public sealed class VocToMkaLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to MKA";
}
