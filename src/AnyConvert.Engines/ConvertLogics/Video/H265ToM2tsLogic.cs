using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → M2TS.</summary>
public sealed class H265ToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to M2TS";
}
