using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → VOC.</summary>
public sealed class DffToVocLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to VOC";
}
