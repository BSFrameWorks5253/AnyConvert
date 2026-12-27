using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → TAR.</summary>
public sealed class DebToTarLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to TAR";
}
