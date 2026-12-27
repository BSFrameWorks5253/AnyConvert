using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → AU.</summary>
public sealed class AiffToAuLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to AU";
}
