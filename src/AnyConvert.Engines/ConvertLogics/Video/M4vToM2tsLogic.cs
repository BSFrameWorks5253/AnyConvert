using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → M2TS.</summary>
public sealed class M4vToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to M2TS";
}
