using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → XZ.</summary>
public sealed class JarToXzLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to XZ";
}
