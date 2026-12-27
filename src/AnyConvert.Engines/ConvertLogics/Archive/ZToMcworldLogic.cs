using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → Minecraft world.</summary>
public sealed class ZToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to Minecraft world";
}
