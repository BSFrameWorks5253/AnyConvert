using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → E-AC3.</summary>
public sealed class M4rToEac3Logic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to E-AC3";
}
