using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → AC3.</summary>
public sealed class WmaToAc3Logic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to AC3";
}
