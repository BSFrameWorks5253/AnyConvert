using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → TS.</summary>
public sealed class ThreegpToTsLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to TS";
}
