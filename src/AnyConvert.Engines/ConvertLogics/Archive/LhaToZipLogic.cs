using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → ZIP.</summary>
public sealed class LhaToZipLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to ZIP";
}
