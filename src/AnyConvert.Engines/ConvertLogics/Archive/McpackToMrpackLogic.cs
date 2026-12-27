using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → Modrinth modpack.</summary>
public sealed class McpackToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to Modrinth modpack";
}
