using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → Minecraft add-on.</summary>
public sealed class JarToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to Minecraft add-on";
}
