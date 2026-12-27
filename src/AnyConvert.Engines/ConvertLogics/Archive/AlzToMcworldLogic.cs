using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → Minecraft world.</summary>
public sealed class AlzToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to Minecraft world";
}
