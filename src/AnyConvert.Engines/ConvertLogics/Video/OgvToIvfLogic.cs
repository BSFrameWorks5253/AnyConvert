using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → IVF.</summary>
public sealed class OgvToIvfLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to IVF";
}
