using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → Minecraft add-on.</summary>
public sealed class GzToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to Minecraft add-on";
}
