using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → TS.</summary>
public sealed class ModToTsLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to TS";
}
