using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.BZ2 → TAR.GZ.</summary>
public sealed class Tbz2ToTgzLogic : ConversionPairLogicBase
{
    public override string From => "tbz2";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.BZ2 to TAR.GZ";
}
