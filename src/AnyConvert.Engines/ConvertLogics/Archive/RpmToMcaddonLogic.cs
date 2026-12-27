using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → Minecraft add-on.</summary>
public sealed class RpmToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to Minecraft add-on";
}
