using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → AC3.</summary>
public sealed class ThreegpToAc3Logic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to AC3";
}
