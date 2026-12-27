using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → Minecraft world.</summary>
public sealed class LzToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to Minecraft world";
}
