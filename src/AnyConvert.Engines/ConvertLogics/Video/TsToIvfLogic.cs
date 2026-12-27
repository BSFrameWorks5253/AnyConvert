using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → IVF.</summary>
public sealed class TsToIvfLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to IVF";
}
