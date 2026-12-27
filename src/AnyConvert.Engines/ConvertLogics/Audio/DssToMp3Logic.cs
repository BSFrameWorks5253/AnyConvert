using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → MP3.</summary>
public sealed class DssToMp3Logic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to MP3";
}
