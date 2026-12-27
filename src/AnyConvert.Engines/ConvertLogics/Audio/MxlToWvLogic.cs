using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MXL (compressed MusicXML) → WavPack.</summary>
public sealed class MxlToWvLogic : ConversionPairLogicBase
{
    public override string From => "mxl";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MXL (compressed MusicXML) to WavPack";
}
