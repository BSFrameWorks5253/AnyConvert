using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → TAR.GZ.</summary>
public sealed class DebToTgzLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to TAR.GZ";
}
