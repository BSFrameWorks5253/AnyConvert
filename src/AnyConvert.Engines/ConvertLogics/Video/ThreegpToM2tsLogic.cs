using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → M2TS.</summary>
public sealed class ThreegpToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to M2TS";
}
