using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → Minecraft world template.</summary>
public sealed class DmgToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to Minecraft world template";
}
