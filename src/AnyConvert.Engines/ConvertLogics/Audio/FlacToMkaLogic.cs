using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → MKA.</summary>
public sealed class FlacToMkaLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to MKA";
}
