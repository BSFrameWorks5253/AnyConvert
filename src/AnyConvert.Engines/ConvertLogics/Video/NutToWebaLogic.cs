using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → WEBA.</summary>
public sealed class NutToWebaLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to WEBA";
}
