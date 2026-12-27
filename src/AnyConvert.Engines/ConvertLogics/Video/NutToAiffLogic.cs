using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → AIFF.</summary>
public sealed class NutToAiffLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to AIFF";
}
