using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → WEBA.</summary>
public sealed class UsmToWebaLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to WEBA";
}
