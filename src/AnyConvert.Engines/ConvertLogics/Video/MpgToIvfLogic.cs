using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → IVF.</summary>
public sealed class MpgToIvfLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to IVF";
}
