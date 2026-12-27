using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → AIFF.</summary>
public sealed class FlcToAiffLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to AIFF";
}
