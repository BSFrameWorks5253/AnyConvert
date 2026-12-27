using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → AC3.</summary>
public sealed class NovToAc3Logic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to AC3";
}
