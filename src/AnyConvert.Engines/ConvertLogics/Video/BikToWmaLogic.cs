using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → WMA.</summary>
public sealed class BikToWmaLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to WMA";
}
