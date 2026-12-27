using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → AIFF.</summary>
public sealed class RmToAiffLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to AIFF";
}
