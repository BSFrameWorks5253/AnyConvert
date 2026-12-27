using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → E-AC3.</summary>
public sealed class SpxToEac3Logic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to E-AC3";
}
