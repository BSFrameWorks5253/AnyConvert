using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → CAF.</summary>
public sealed class MpcToCafLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to CAF";
}
