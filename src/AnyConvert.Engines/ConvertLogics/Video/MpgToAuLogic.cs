using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → AU.</summary>
public sealed class MpgToAuLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to AU";
}
