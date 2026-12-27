using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → FLAC.</summary>
public sealed class WebaToFlacLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to FLAC";
}
