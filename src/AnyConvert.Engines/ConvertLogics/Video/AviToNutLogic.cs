using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → NUT.</summary>
public sealed class AviToNutLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to NUT";
}
