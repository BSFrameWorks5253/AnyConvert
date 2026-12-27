using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → IVF.</summary>
public sealed class DvToIvfLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to IVF";
}
