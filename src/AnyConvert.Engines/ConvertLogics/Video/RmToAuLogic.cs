using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → AU.</summary>
public sealed class RmToAuLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to AU";
}
