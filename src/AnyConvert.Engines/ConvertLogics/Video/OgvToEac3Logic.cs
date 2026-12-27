using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → E-AC3.</summary>
public sealed class OgvToEac3Logic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to E-AC3";
}
