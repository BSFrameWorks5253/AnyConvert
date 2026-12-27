using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → BZ2.</summary>
public sealed class DebToBz2Logic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to BZ2";
}
