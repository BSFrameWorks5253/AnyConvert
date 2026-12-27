using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → AIFF.</summary>
public sealed class ThreegpToAiffLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to AIFF";
}
