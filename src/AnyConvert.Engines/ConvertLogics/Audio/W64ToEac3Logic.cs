using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → E-AC3.</summary>
public sealed class W64ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to E-AC3";
}
