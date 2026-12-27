using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → M2TS.</summary>
public sealed class ModToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to M2TS";
}
