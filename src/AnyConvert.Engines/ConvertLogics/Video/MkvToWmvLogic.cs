using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → WMV.</summary>
public sealed class MkvToWmvLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to WMV";
}
