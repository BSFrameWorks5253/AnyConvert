using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → TAR.BZ2.</summary>
public sealed class AlzToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to TAR.BZ2";
}
