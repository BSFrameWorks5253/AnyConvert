using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → NUT.</summary>
public sealed class BikToNutLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to NUT";
}
