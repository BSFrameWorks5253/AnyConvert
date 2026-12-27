using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → NUT.</summary>
public sealed class UsmToNutLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to NUT";
}
