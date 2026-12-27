using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → Minecraft world template.</summary>
public sealed class MrpackToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to Minecraft world template";
}
