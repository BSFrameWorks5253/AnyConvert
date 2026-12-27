using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → TAR.BZ2.</summary>
public sealed class TzToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to TAR.BZ2";
}
