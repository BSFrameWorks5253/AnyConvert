using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → Minecraft world.</summary>
public sealed class TzstToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to Minecraft world";
}
