using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → OPUS.</summary>
public sealed class BikToOpusLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to OPUS";
}
