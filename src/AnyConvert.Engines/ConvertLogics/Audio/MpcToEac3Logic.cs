using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → E-AC3.</summary>
public sealed class MpcToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to E-AC3";
}
