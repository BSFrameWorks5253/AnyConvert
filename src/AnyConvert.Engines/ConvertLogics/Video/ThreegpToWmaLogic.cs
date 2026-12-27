using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → WMA.</summary>
public sealed class ThreegpToWmaLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to WMA";
}
