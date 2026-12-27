using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → MKA.</summary>
public sealed class WvToMkaLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to MKA";
}
