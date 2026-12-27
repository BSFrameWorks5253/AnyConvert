using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → Minecraft add-on.</summary>
public sealed class LzToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to Minecraft add-on";
}
