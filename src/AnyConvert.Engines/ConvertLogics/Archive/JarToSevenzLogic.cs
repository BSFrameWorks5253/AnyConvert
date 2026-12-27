using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → 7Z.</summary>
public sealed class JarToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to 7Z";
}
