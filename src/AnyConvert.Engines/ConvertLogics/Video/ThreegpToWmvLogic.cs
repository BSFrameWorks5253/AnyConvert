using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → WMV.</summary>
public sealed class ThreegpToWmvLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to WMV";
}
