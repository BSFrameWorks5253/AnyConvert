using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → CAF.</summary>
public sealed class OpusToCafLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to CAF";
}
