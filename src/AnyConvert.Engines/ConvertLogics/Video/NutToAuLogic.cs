using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → AU.</summary>
public sealed class NutToAuLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to AU";
}
