using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → ZIP.</summary>
public sealed class TarToZipLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to ZIP";
}
