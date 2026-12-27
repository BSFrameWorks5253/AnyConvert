using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → WavPack.</summary>
public sealed class DssToWvLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to WavPack";
}
