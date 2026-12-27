using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → TS.</summary>
public sealed class IvfToTsLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to TS";
}
