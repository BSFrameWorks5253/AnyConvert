using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → AIFF.</summary>
public sealed class MkaToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to AIFF";
}
