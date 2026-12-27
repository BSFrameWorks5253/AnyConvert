using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → 3GP.</summary>
public sealed class BikToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to 3GP";
}
