using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MKV.</summary>
public sealed class WmvToMkvLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MKV";
}
