using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → AC3.</summary>
public sealed class CavsToAc3Logic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to AC3";
}
