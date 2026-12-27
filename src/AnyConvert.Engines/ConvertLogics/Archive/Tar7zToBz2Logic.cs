using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → BZ2.</summary>
public sealed class Tar7zToBz2Logic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to BZ2";
}
