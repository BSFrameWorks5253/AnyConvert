using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → AC3.</summary>
public sealed class RmToAc3Logic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to AC3";
}
