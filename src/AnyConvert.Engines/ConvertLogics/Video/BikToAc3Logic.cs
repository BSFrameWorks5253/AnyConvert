using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → AC3.</summary>
public sealed class BikToAc3Logic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to AC3";
}
