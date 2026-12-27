using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4B → E-AC3.</summary>
public sealed class M4bToEac3Logic : ConversionPairLogicBase
{
    public override string From => "m4b";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4B to E-AC3";
}
