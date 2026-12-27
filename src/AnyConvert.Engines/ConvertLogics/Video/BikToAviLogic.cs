using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → AVI.</summary>
public sealed class BikToAviLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to AVI";
}
