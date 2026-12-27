using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → Minecraft add-on.</summary>
public sealed class XzToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to Minecraft add-on";
}
