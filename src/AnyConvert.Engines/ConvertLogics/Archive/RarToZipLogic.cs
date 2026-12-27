using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → ZIP.</summary>
public sealed class RarToZipLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to ZIP";
}
