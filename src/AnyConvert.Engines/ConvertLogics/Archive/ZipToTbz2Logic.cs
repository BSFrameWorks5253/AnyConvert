using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → TAR.BZ2.</summary>
public sealed class ZipToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to TAR.BZ2";
}
