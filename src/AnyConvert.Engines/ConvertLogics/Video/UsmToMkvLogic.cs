using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MKV.</summary>
public sealed class UsmToMkvLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MKV";
}
