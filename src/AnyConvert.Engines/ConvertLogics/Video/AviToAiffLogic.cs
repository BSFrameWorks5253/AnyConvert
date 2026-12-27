using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → AIFF.</summary>
public sealed class AviToAiffLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to AIFF";
}
