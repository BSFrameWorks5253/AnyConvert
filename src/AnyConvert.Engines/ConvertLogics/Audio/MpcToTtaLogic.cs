using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → TTA.</summary>
public sealed class MpcToTtaLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to TTA";
}
