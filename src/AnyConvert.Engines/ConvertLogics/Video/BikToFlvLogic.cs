using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → FLV.</summary>
public sealed class BikToFlvLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to FLV";
}
