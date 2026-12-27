using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → AIFF.</summary>
public sealed class DvToAiffLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to AIFF";
}
