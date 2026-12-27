using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → M2TS.</summary>
public sealed class SwfToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to M2TS";
}
