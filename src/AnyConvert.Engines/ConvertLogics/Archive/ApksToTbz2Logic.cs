using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → TAR.BZ2.</summary>
public sealed class ApksToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to TAR.BZ2";
}
