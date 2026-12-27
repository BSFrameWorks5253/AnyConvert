using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → OGV.</summary>
public sealed class WtvToOgvLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to OGV";
}
