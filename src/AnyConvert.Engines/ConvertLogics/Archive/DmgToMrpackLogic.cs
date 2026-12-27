using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → Modrinth modpack.</summary>
public sealed class DmgToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to Modrinth modpack";
}
