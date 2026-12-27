using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → TAR.</summary>
public sealed class DmgToTarLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to TAR";
}
