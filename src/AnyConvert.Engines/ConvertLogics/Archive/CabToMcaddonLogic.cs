using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → Minecraft add-on.</summary>
public sealed class CabToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to Minecraft add-on";
}
