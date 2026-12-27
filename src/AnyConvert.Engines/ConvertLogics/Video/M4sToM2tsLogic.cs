using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → M2TS.</summary>
public sealed class M4sToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to M2TS";
}
