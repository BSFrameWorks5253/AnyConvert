using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → AU.</summary>
public sealed class MkvToAuLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to AU";
}
