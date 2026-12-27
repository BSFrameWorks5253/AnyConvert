using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → MXF.</summary>
public sealed class CavsToMxfLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to MXF";
}
