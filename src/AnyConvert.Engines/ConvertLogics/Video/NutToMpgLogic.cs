using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → MPEG.</summary>
public sealed class NutToMpgLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to MPEG";
}
