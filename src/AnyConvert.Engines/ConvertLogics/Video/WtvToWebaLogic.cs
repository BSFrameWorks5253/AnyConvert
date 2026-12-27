using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → WEBA.</summary>
public sealed class WtvToWebaLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to WEBA";
}
