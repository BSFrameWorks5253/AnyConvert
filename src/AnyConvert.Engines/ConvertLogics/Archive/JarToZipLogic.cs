using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → ZIP.</summary>
public sealed class JarToZipLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to ZIP";
}
