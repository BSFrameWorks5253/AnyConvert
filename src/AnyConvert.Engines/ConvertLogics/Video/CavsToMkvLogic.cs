using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → MKV.</summary>
public sealed class CavsToMkvLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to MKV";
}
