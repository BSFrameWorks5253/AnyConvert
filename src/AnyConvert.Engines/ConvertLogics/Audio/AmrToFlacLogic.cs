using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → FLAC.</summary>
public sealed class AmrToFlacLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to FLAC";
}
