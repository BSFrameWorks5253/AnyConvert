using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → BZ2.</summary>
public sealed class JarToBz2Logic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to BZ2";
}
