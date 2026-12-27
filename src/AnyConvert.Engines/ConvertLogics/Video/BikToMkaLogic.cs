using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MKA.</summary>
public sealed class BikToMkaLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MKA";
}
