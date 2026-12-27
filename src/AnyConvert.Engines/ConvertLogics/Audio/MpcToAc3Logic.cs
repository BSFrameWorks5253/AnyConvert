using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → AC3.</summary>
public sealed class MpcToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to AC3";
}
