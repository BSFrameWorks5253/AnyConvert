using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → ZIP.</summary>
public sealed class ZstToZipLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to ZIP";
}
