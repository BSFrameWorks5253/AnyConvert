using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → 7Z.</summary>
public sealed class Bz2ToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to 7Z";
}
