using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → TAR.BZ2.</summary>
public sealed class ArjToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to TAR.BZ2";
}
