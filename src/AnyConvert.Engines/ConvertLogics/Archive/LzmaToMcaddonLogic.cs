using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → Minecraft add-on.</summary>
public sealed class LzmaToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to Minecraft add-on";
}
