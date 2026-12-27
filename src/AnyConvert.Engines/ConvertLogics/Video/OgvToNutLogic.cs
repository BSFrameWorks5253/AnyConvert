using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → NUT.</summary>
public sealed class OgvToNutLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to NUT";
}
