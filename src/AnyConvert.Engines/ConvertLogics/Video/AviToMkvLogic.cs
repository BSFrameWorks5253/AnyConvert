using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MKV.</summary>
public sealed class AviToMkvLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MKV";
}
