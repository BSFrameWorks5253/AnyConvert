using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → AC3.</summary>
public sealed class FlcToAc3Logic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to AC3";
}
