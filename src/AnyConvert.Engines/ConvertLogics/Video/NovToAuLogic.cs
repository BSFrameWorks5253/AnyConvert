using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → AU.</summary>
public sealed class NovToAuLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to AU";
}
