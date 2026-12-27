using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → CAF.</summary>
public sealed class AacToCafLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to CAF";
}
