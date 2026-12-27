using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → VOC.</summary>
public sealed class Aup4ToVocLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to VOC";
}
