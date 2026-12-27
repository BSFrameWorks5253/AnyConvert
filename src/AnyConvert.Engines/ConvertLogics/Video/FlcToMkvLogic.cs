using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MKV.</summary>
public sealed class FlcToMkvLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MKV";
}
