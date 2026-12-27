using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → WEBA.</summary>
public sealed class OgvToWebaLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to WEBA";
}
