using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → WMA.</summary>
public sealed class MpcToWmaLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to WMA";
}
