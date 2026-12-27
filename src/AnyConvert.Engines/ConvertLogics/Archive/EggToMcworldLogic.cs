using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → Minecraft world.</summary>
public sealed class EggToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to Minecraft world";
}
