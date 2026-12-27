using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → AU.</summary>
public sealed class UsmToAuLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to AU";
}
