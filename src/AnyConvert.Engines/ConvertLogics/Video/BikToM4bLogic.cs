using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → M4B.</summary>
public sealed class BikToM4bLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to M4B";
}
