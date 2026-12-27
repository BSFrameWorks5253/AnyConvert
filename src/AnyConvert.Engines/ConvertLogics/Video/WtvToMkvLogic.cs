using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MKV.</summary>
public sealed class WtvToMkvLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MKV";
}
