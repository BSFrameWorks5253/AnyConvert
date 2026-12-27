using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → AU.</summary>
public sealed class AacToAuLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to AU";
}
