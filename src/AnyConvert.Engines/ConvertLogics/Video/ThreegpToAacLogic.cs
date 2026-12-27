using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → AAC.</summary>
public sealed class ThreegpToAacLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to AAC";
}
