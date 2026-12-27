using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → ZIP.</summary>
public sealed class TgzToZipLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to ZIP";
}
