using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → AAC.</summary>
public sealed class MpcToAacLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to AAC";
}
