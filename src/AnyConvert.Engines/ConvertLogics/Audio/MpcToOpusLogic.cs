using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → OPUS.</summary>
public sealed class MpcToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to OPUS";
}
