using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → CAF.</summary>
public sealed class BikToCafLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to CAF";
}
