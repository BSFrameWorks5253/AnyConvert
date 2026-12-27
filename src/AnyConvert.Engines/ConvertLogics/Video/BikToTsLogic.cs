using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → TS.</summary>
public sealed class BikToTsLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to TS";
}
