using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → AC3.</summary>
public sealed class TakToAc3Logic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to AC3";
}
