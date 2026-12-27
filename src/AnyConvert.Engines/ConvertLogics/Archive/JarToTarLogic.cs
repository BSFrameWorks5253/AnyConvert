using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → TAR.</summary>
public sealed class JarToTarLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to TAR";
}
