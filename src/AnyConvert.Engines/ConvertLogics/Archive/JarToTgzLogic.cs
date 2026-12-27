using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → TAR.GZ.</summary>
public sealed class JarToTgzLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to TAR.GZ";
}
