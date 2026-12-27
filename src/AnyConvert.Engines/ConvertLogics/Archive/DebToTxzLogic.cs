using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → TAR.XZ.</summary>
public sealed class DebToTxzLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to TAR.XZ";
}
