using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MPEG.</summary>
public sealed class FlcToMpgLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MPEG";
}
