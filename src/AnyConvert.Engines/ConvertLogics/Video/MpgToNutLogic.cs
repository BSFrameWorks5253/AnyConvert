using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → NUT.</summary>
public sealed class MpgToNutLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to NUT";
}
