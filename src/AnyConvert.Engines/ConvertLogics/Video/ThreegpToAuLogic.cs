using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → AU.</summary>
public sealed class ThreegpToAuLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to AU";
}
