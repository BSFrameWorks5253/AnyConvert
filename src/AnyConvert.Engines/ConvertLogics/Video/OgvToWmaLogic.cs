using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → WMA.</summary>
public sealed class OgvToWmaLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to WMA";
}
