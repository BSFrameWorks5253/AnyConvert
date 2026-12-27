using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → DV.</summary>
public sealed class BikToDvLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to DV";
}
