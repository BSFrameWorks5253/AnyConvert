using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → M2TS.</summary>
public sealed class MpgToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to M2TS";
}
