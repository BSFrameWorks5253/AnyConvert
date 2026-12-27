using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → E-AC3.</summary>
public sealed class BikToEac3Logic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to E-AC3";
}
