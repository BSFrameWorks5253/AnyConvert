using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → FLV.</summary>
public sealed class FlcToFlvLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to FLV";
}
