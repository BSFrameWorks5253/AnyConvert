using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → 3GP.</summary>
public sealed class WmvToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to 3GP";
}
