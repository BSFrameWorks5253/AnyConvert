using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → Minecraft pack.</summary>
public sealed class MrpackToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to Minecraft pack";
}
