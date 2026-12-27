using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → Minecraft world.</summary>
public sealed class LzmaToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to Minecraft world";
}
