using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → M2TS.</summary>
public sealed class BikToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to M2TS";
}
