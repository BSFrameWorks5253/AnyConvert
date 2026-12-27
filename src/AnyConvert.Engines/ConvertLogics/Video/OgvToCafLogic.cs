using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → CAF.</summary>
public sealed class OgvToCafLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to CAF";
}
