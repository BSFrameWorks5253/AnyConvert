using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → Minecraft world.</summary>
public sealed class TarToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to Minecraft world";
}
