using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.BZ2 → GZ.</summary>
public sealed class Tbz2ToGzLogic : ConversionPairLogicBase
{
    public override string From => "tbz2";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.BZ2 to GZ";
}
