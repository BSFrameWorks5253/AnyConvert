using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → XZ.</summary>
public sealed class ZipToXzLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to XZ";
}
