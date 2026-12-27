using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → AMR.</summary>
public sealed class MpcToAmrLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to AMR";
}
