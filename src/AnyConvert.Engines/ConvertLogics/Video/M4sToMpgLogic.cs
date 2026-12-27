using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → MPEG.</summary>
public sealed class M4sToMpgLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to MPEG";
}
