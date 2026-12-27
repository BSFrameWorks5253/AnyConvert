using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → GZ.</summary>
public sealed class Bz2ToGzLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to GZ";
}
