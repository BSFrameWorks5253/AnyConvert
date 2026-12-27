using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → WavPack.</summary>
public sealed class DsfToWvLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to WavPack";
}
