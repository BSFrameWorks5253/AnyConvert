using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → Minecraft pack.</summary>
public sealed class JarToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to Minecraft pack";
}
