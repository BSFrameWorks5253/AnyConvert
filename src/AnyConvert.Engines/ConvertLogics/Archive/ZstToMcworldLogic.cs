using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → Minecraft world.</summary>
public sealed class ZstToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to Minecraft world";
}
