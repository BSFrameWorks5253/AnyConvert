using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → FLV.</summary>
public sealed class MkvToFlvLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to FLV";
}
