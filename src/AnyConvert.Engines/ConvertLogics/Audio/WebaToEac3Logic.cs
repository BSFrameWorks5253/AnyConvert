using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → E-AC3.</summary>
public sealed class WebaToEac3Logic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to E-AC3";
}
