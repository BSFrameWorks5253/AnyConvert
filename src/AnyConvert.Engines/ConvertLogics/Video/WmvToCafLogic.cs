using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → CAF.</summary>
public sealed class WmvToCafLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to CAF";
}
