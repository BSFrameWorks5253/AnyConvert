using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → AAC.</summary>
public sealed class CavsToAacLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to AAC";
}
