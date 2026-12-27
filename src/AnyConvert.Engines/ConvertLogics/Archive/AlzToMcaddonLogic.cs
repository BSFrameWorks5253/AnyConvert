using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → Minecraft add-on.</summary>
public sealed class AlzToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to Minecraft add-on";
}
