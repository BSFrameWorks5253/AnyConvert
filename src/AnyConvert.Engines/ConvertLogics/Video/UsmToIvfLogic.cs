using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → IVF.</summary>
public sealed class UsmToIvfLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to IVF";
}
