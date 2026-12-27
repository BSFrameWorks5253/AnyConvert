using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → AMR.</summary>
public sealed class WvToAmrLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to AMR";
}
