using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → E-AC3.</summary>
public sealed class MkaToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to E-AC3";
}
