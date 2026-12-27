using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → 7Z.</summary>
public sealed class ZipToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to 7Z";
}
