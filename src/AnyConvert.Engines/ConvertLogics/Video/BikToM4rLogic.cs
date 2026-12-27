using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → M4R.</summary>
public sealed class BikToM4rLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to M4R";
}
