using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → MPEG.</summary>
public sealed class MovToMpgLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to MPEG";
}
