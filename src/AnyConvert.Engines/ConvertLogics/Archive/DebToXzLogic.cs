using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → XZ.</summary>
public sealed class DebToXzLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to XZ";
}
