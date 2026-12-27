using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → VOC.</summary>
public sealed class MpcToVocLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to VOC";
}
