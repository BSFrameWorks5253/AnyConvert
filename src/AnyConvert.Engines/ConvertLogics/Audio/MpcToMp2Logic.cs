using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → MP2.</summary>
public sealed class MpcToMp2Logic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to MP2";
}
