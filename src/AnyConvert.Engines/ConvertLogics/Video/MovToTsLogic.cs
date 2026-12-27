using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → TS.</summary>
public sealed class MovToTsLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to TS";
}
