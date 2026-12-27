using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → TAR.BZ2.</summary>
public sealed class DebToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to TAR.BZ2";
}
