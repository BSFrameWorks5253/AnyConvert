using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → Minecraft world.</summary>
public sealed class RarToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to Minecraft world";
}
