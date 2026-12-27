using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → AU.</summary>
public sealed class MkaToAuLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to AU";
}
