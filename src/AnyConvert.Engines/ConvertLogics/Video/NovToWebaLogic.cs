using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → WEBA.</summary>
public sealed class NovToWebaLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to WEBA";
}
