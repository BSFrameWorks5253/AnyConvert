using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → WEBM.</summary>
public sealed class MkvToWebmLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to WEBM";
}
