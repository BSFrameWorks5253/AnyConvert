using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → Minecraft world.</summary>
public sealed class CabToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to Minecraft world";
}
