using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MPEG.</summary>
public sealed class OgvToMpgLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MPEG";
}
