using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → TAR.BZ2.</summary>
public sealed class RarToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to TAR.BZ2";
}
