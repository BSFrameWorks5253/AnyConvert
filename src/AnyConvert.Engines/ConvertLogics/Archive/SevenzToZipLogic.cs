using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → ZIP.</summary>
public sealed class SevenzToZipLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to ZIP";
}
