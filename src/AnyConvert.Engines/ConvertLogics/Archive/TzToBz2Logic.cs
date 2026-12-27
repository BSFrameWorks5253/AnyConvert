using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → BZ2.</summary>
public sealed class TzToBz2Logic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to BZ2";
}
