using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → E-AC3.</summary>
public sealed class WmvToEac3Logic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to E-AC3";
}
