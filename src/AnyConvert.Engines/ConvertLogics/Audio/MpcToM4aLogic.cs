using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → M4A.</summary>
public sealed class MpcToM4aLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to M4A";
}
