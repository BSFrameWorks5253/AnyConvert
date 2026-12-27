using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → AAC.</summary>
public sealed class OgvToAacLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to AAC";
}
