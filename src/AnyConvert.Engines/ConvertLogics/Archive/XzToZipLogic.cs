using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → ZIP.</summary>
public sealed class XzToZipLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to ZIP";
}
