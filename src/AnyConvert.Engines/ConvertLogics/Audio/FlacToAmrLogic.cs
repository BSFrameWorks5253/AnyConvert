using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → AMR.</summary>
public sealed class FlacToAmrLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to AMR";
}
