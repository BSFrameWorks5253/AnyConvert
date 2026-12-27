using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → TAR.BZ2.</summary>
public sealed class JarToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to TAR.BZ2";
}
