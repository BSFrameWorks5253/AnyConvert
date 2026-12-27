using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MPEG.</summary>
public sealed class BikToMpgLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MPEG";
}
