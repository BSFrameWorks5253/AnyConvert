using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → Minecraft add-on.</summary>
public sealed class TarToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to Minecraft add-on";
}
