using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → BZ2.</summary>
public sealed class AlzToBz2Logic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to BZ2";
}
