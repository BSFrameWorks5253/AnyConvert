using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → XZ.</summary>
public sealed class TgzToXzLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to XZ";
}
