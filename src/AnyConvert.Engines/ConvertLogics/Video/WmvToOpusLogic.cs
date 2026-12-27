using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → OPUS.</summary>
public sealed class WmvToOpusLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to OPUS";
}
