using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → ZIP.</summary>
public sealed class ArjToZipLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to ZIP";
}
