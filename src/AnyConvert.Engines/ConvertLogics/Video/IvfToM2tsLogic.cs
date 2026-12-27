using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → M2TS.</summary>
public sealed class IvfToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to M2TS";
}
