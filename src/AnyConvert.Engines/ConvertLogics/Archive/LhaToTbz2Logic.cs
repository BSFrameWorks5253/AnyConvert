using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → TAR.BZ2.</summary>
public sealed class LhaToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to TAR.BZ2";
}
