using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → E-AC3.</summary>
public sealed class ThreegpToEac3Logic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to E-AC3";
}
