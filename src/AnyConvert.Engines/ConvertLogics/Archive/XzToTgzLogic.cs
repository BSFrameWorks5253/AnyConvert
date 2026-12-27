using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → TAR.GZ.</summary>
public sealed class XzToTgzLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to TAR.GZ";
}
