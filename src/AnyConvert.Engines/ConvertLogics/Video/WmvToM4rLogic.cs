using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → M4R.</summary>
public sealed class WmvToM4rLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to M4R";
}
