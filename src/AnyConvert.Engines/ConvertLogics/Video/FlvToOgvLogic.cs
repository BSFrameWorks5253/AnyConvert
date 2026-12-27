using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → OGV.</summary>
public sealed class FlvToOgvLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to OGV";
}
