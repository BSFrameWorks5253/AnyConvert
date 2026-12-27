using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → Minecraft add-on.</summary>
public sealed class RarToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to Minecraft add-on";
}
