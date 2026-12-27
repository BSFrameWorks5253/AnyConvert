using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → Minecraft world.</summary>
public sealed class ZxpToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to Minecraft world";
}
