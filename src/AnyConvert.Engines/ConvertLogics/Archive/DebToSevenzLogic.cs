using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → 7Z.</summary>
public sealed class DebToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to 7Z";
}
