using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → Minecraft world.</summary>
public sealed class ArjToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to Minecraft world";
}
