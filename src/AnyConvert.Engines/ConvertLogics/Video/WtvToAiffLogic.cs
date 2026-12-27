using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → AIFF.</summary>
public sealed class WtvToAiffLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to AIFF";
}
