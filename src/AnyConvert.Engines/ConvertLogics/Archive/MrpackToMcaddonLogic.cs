using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → Minecraft add-on.</summary>
public sealed class MrpackToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to Minecraft add-on";
}
