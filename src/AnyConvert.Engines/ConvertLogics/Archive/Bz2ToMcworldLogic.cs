using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → Minecraft world.</summary>
public sealed class Bz2ToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to Minecraft world";
}
