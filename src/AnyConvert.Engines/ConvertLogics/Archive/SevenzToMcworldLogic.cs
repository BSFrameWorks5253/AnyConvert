using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → Minecraft world.</summary>
public sealed class SevenzToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to Minecraft world";
}
