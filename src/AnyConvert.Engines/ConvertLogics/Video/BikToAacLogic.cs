using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → AAC.</summary>
public sealed class BikToAacLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to AAC";
}
