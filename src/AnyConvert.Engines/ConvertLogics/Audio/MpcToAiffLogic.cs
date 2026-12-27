using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → AIFF.</summary>
public sealed class MpcToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to AIFF";
}
