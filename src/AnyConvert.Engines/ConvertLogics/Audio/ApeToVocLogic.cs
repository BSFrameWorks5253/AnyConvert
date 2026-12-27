using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → VOC.</summary>
public sealed class ApeToVocLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to VOC";
}
