using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → TAR.</summary>
public sealed class XzToTarLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to TAR";
}
