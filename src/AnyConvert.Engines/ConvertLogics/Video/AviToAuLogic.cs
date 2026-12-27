using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → AU.</summary>
public sealed class AviToAuLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to AU";
}
