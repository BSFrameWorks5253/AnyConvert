using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → IVF.</summary>
public sealed class FlcToIvfLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to IVF";
}
