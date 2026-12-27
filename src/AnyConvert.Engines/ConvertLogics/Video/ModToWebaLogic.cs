using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → WEBA.</summary>
public sealed class ModToWebaLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to WEBA";
}
