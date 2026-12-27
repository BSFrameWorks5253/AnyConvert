using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → ZIP.</summary>
public sealed class AlzToZipLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to ZIP";
}
