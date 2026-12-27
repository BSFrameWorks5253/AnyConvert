using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → Minecraft world.</summary>
public sealed class DebToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to Minecraft world";
}
