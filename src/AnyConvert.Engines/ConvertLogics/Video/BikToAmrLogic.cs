using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → AMR.</summary>
public sealed class BikToAmrLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to AMR";
}
