using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → WMV.</summary>
public sealed class BikToWmvLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to WMV";
}
