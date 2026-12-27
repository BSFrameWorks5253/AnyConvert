using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → Minecraft add-on.</summary>
public sealed class ZstToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to Minecraft add-on";
}
