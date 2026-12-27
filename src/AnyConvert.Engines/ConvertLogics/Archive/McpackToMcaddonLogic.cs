using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → Minecraft add-on.</summary>
public sealed class McpackToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to Minecraft add-on";
}
