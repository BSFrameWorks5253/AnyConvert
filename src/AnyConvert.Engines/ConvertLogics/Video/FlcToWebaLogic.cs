using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → WEBA.</summary>
public sealed class FlcToWebaLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to WEBA";
}
