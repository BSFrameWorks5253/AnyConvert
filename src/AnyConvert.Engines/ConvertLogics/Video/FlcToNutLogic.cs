using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → NUT.</summary>
public sealed class FlcToNutLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to NUT";
}
