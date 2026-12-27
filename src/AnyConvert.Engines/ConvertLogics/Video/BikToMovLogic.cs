using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MOV.</summary>
public sealed class BikToMovLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MOV";
}
