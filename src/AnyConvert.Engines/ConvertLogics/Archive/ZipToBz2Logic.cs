using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → BZ2.</summary>
public sealed class ZipToBz2Logic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to BZ2";
}
