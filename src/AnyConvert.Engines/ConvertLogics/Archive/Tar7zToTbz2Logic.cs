using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → TAR.BZ2.</summary>
public sealed class Tar7zToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to TAR.BZ2";
}
