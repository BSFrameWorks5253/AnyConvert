using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → CAF.</summary>
public sealed class FlcToCafLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to CAF";
}
