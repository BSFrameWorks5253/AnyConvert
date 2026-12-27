using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → IVF.</summary>
public sealed class WtvToIvfLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to IVF";
}
