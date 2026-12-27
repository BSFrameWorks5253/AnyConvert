using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → AC3.</summary>
public sealed class W64ToAc3Logic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to AC3";
}
