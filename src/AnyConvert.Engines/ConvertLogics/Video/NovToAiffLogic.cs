using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → AIFF.</summary>
public sealed class NovToAiffLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to AIFF";
}
