using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → VOC.</summary>
public sealed class CafToVocLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to VOC";
}
