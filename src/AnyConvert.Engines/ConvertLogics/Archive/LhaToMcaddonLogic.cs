using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → Minecraft add-on.</summary>
public sealed class LhaToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to Minecraft add-on";
}
