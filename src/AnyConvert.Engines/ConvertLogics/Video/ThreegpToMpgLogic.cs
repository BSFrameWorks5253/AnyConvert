using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → MPEG.</summary>
public sealed class ThreegpToMpgLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to MPEG";
}
