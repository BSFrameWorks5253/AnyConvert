using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → M4A.</summary>
public sealed class OgvToM4aLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to M4A";
}
