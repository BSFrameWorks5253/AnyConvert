using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → Modrinth modpack.</summary>
public sealed class JarToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to Modrinth modpack";
}
