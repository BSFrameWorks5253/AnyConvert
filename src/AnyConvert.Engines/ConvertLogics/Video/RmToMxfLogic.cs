using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → MXF.</summary>
public sealed class RmToMxfLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to MXF";
}
