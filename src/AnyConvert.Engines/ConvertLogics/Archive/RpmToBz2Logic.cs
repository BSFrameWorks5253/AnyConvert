using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → BZ2.</summary>
public sealed class RpmToBz2Logic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to BZ2";
}
