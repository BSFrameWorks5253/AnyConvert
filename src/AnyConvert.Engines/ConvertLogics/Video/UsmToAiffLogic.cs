using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → AIFF.</summary>
public sealed class UsmToAiffLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to AIFF";
}
