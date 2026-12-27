using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → Minecraft world.</summary>
public sealed class JarToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to Minecraft world";
}
