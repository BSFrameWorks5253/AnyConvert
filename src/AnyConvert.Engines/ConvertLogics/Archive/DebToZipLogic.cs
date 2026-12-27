using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → ZIP.</summary>
public sealed class DebToZipLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to ZIP";
}
