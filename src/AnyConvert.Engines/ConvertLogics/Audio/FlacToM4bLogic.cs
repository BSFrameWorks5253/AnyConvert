using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → M4B.</summary>
public sealed class FlacToM4bLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to M4B";
}
