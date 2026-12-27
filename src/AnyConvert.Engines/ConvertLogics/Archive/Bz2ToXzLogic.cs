using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → XZ.</summary>
public sealed class Bz2ToXzLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to XZ";
}
