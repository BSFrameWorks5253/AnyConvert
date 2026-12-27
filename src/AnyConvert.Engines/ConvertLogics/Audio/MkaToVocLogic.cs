using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → VOC.</summary>
public sealed class MkaToVocLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to VOC";
}
