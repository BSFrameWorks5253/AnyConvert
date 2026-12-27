using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → Garry's Mod addon (GMA).</summary>
public sealed class JarToGmaLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to Garry's Mod addon (GMA)";
}
