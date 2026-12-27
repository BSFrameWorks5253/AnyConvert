using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → TTA.</summary>
public sealed class ModToTtaLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to TTA";
}
