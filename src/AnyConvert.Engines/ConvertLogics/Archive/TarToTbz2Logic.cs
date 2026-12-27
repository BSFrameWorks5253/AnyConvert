using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → TAR.BZ2.</summary>
public sealed class TarToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to TAR.BZ2";
}
