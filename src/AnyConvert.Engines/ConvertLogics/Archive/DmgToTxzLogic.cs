using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → TAR.XZ.</summary>
public sealed class DmgToTxzLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to TAR.XZ";
}
