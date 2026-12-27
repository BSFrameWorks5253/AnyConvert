using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → Minecraft add-on.</summary>
public sealed class TzstToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to Minecraft add-on";
}
