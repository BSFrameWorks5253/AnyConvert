using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → TAR.BZ2.</summary>
public sealed class RpmToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to TAR.BZ2";
}
