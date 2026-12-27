using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → CAF.</summary>
public sealed class FlacToCafLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to CAF";
}
