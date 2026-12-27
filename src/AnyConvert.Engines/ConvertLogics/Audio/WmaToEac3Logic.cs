using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → E-AC3.</summary>
public sealed class WmaToEac3Logic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to E-AC3";
}
