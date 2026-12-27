using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → AC3.</summary>
public sealed class UsmToAc3Logic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to AC3";
}
