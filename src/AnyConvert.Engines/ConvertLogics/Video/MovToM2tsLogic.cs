using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → M2TS.</summary>
public sealed class MovToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to M2TS";
}
