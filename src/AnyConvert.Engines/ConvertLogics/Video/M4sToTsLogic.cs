using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → TS.</summary>
public sealed class M4sToTsLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to TS";
}
