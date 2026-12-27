using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → GZ.</summary>
public sealed class ZipToGzLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to GZ";
}
