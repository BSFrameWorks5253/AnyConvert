using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → GZ.</summary>
public sealed class JarToGzLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to GZ";
}
