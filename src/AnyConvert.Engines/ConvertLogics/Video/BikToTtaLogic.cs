using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → TTA.</summary>
public sealed class BikToTtaLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to TTA";
}
