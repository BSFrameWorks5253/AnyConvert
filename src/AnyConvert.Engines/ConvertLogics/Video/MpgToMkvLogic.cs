using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → MKV.</summary>
public sealed class MpgToMkvLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to MKV";
}
