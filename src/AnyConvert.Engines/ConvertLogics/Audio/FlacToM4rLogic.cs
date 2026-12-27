using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → M4R.</summary>
public sealed class FlacToM4rLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to M4R";
}
