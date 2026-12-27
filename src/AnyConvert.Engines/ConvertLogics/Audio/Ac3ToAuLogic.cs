using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → AU.</summary>
public sealed class Ac3ToAuLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to AU";
}
