using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → AU.</summary>
public sealed class OpusToAuLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to AU";
}
