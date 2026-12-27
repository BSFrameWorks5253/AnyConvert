using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MKV.</summary>
public sealed class OgvToMkvLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MKV";
}
