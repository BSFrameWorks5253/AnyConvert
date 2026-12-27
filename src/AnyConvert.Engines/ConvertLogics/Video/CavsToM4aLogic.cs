using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → M4A.</summary>
public sealed class CavsToM4aLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to M4A";
}
