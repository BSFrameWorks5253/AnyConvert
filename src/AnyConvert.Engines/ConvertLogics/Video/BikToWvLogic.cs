using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → WavPack.</summary>
public sealed class BikToWvLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to WavPack";
}
