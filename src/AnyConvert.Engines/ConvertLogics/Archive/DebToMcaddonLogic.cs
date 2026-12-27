using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → Minecraft add-on.</summary>
public sealed class DebToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to Minecraft add-on";
}
