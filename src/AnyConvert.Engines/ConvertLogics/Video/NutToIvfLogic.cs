using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → IVF.</summary>
public sealed class NutToIvfLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to IVF";
}
