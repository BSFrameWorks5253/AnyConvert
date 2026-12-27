using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → AU.</summary>
public sealed class Eac3ToAuLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to AU";
}
