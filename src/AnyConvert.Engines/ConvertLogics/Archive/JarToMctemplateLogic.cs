using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for JAR → Minecraft world template.</summary>
public sealed class JarToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "jar";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "JAR to Minecraft world template";
}
