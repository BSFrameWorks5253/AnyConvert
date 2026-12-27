using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → ZIP.</summary>
public sealed class TlzToZipLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to ZIP";
}
