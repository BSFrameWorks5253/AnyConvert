using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → NUT.</summary>
public sealed class DvToNutLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to NUT";
}
