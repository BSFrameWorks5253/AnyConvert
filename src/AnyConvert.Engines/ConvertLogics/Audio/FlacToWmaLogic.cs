using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → WMA.</summary>
public sealed class FlacToWmaLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to WMA";
}
