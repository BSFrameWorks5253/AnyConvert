using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → NUT.</summary>
public sealed class ThreegpToNutLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to NUT";
}
