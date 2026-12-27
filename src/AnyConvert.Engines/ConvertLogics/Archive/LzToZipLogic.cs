using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → ZIP.</summary>
public sealed class LzToZipLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to ZIP";
}
