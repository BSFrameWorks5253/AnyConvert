using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MPEG.</summary>
public sealed class UsmToMpgLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MPEG";
}
