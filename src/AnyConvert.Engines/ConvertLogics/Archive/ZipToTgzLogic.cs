using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → TAR.GZ.</summary>
public sealed class ZipToTgzLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to TAR.GZ";
}
