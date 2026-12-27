using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → AIFF.</summary>
public sealed class BikToAiffLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to AIFF";
}
