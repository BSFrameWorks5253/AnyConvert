using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.BZ2 → Minecraft world.</summary>
public sealed class Tbz2ToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "tbz2";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.BZ2 to Minecraft world";
}
