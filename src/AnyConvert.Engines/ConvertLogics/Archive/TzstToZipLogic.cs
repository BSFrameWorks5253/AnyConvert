using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → ZIP.</summary>
public sealed class TzstToZipLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to ZIP";
}
