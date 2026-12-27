using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → VOB.</summary>
public sealed class BikToVobLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to VOB";
}
