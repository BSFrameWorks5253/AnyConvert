using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → AU.</summary>
public sealed class ModToAuLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to AU";
}
