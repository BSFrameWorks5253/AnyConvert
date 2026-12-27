using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MXF.</summary>
public sealed class TsToMxfLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MXF";
}
