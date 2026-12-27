using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → WEBA.</summary>
public sealed class BikToWebaLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to WEBA";
}
