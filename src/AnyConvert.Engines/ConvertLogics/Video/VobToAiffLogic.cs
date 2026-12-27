using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → AIFF.</summary>
public sealed class VobToAiffLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to AIFF";
}
