using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → OGV.</summary>
public sealed class BikToOgvLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to OGV";
}
