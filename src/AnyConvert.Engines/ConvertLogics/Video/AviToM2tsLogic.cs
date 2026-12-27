using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → M2TS.</summary>
public sealed class AviToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to M2TS";
}
