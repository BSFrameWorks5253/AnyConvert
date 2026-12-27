using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → TAR.</summary>
public sealed class Bz2ToTarLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to TAR";
}
