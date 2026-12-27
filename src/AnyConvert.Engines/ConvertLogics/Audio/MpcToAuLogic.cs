using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → AU.</summary>
public sealed class MpcToAuLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to AU";
}
