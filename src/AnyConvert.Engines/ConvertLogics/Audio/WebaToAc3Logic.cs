using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → AC3.</summary>
public sealed class WebaToAc3Logic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to AC3";
}
