using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → ZIP.</summary>
public sealed class IsoToZipLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to ZIP";
}
