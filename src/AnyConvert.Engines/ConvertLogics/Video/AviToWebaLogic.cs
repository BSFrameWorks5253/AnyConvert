using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → WEBA.</summary>
public sealed class AviToWebaLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to WEBA";
}
