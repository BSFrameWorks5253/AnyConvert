using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → IVF.</summary>
public sealed class M4vToIvfLogic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to IVF";
}
