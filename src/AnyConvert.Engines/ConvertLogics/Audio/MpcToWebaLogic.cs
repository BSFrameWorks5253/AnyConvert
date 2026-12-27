using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → WEBA.</summary>
public sealed class MpcToWebaLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to WEBA";
}
