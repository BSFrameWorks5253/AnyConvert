using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → AC3.</summary>
public sealed class SpxToAc3Logic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to AC3";
}
