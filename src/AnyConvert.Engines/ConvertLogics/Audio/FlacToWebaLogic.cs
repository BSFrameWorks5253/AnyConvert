using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → WEBA.</summary>
public sealed class FlacToWebaLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to WEBA";
}
