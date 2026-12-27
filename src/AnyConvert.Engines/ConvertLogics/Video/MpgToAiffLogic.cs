using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → AIFF.</summary>
public sealed class MpgToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to AIFF";
}
