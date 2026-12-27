using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → AU.</summary>
public sealed class BikToAuLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to AU";
}
