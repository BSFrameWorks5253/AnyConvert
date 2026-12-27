using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4A → FLAC.</summary>
public sealed class M4aToFlacLogic : ConversionPairLogicBase
{
    public override string From => "m4a";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4A to FLAC";
}
