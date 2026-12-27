using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MPEG.</summary>
public sealed class DvToMpgLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MPEG";
}
