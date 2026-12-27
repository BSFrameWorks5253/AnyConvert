using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → AU.</summary>
public sealed class DvToAuLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to AU";
}
