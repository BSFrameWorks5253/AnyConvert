using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → AC3.</summary>
public sealed class Mp2ToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to AC3";
}
