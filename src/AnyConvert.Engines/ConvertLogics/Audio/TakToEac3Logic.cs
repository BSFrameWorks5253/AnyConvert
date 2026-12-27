using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → E-AC3.</summary>
public sealed class TakToEac3Logic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to E-AC3";
}
