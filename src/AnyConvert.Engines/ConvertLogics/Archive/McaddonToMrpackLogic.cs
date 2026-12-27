using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → Modrinth modpack.</summary>
public sealed class McaddonToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to Modrinth modpack";
}
