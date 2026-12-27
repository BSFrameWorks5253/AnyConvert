using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.BZ2 → 7Z.</summary>
public sealed class Tbz2ToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "tbz2";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.BZ2 to 7Z";
}
