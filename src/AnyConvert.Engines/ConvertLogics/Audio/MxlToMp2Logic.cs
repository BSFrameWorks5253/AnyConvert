using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MXL (compressed MusicXML) → MP2.</summary>
public sealed class MxlToMp2Logic : ConversionPairLogicBase
{
    public override string From => "mxl";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MXL (compressed MusicXML) to MP2";
}
