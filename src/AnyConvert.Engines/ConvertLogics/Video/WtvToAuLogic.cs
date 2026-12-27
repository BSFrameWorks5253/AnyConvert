using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → AU.</summary>
public sealed class WtvToAuLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to AU";
}
