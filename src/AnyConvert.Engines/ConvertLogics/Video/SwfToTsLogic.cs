using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → TS.</summary>
public sealed class SwfToTsLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to TS";
}
