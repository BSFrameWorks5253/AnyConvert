using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → AC3.</summary>
public sealed class MkaToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to AC3";
}
