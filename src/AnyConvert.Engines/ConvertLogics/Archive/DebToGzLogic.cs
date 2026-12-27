using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → GZ.</summary>
public sealed class DebToGzLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to GZ";
}
