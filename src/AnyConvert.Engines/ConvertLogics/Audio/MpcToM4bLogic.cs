using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → M4B.</summary>
public sealed class MpcToM4bLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to M4B";
}
