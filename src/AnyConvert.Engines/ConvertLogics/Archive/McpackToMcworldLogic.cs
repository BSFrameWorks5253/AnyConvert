using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → Minecraft world.</summary>
public sealed class McpackToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to Minecraft world";
}
