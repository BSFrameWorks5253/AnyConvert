using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → E-AC3.</summary>
public sealed class CavsToEac3Logic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to E-AC3";
}
