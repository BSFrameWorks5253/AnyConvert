using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → FLV.</summary>
public sealed class OgvToFlvLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to FLV";
}
