using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → Minecraft world.</summary>
public sealed class LhaToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to Minecraft world";
}
