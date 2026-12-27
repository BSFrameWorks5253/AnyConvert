using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → AIFF.</summary>
public sealed class MkvToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to AIFF";
}
