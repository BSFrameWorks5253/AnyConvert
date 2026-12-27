using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → WavPack.</summary>
public sealed class AmrToWvLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to WavPack";
}
