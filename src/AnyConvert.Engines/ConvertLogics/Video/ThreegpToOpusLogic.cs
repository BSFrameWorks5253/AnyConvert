using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → OPUS.</summary>
public sealed class ThreegpToOpusLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to OPUS";
}
