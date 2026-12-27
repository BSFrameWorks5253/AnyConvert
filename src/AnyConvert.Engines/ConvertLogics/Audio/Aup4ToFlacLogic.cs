using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → FLAC.</summary>
public sealed class Aup4ToFlacLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to FLAC";
}
