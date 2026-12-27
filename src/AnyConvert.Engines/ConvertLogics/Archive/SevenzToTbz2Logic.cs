using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → TAR.BZ2.</summary>
public sealed class SevenzToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to TAR.BZ2";
}
