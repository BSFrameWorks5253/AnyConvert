using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → MXF.</summary>
public sealed class NovToMxfLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to MXF";
}
