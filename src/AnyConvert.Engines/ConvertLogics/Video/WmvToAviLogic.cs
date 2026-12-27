using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → AVI.</summary>
public sealed class WmvToAviLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to AVI";
}
