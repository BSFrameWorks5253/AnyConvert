using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → TAR.XZ.</summary>
public sealed class JarToTxzLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to TAR.XZ";
}
