using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → MPEG.</summary>
public sealed class RmToMpgLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to MPEG";
}
