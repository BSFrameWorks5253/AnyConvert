using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → AIFF.</summary>
public sealed class OgvToAiffLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to AIFF";
}
