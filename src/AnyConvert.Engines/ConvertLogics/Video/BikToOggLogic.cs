using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → OGG.</summary>
public sealed class BikToOggLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to OGG";
}
