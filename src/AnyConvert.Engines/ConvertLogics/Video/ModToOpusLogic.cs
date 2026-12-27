using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → OPUS.</summary>
public sealed class ModToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to OPUS";
}
