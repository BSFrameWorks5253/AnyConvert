using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → TAR.</summary>
public sealed class ZipToTarLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to TAR";
}
