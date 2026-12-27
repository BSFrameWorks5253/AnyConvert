using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → WEBA.</summary>
public sealed class DvToWebaLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to WEBA";
}
