using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → IVF.</summary>
public sealed class AviToIvfLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to IVF";
}
