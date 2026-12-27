using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → WEBA.</summary>
public sealed class MpgToWebaLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to WEBA";
}
