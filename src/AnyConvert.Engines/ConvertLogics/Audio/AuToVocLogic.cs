using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → VOC.</summary>
public sealed class AuToVocLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to VOC";
}
