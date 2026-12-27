using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → MKA.</summary>
public sealed class MpcToMkaLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to MKA";
}
