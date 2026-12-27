using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → TAR.</summary>
public sealed class GzToTarLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to TAR";
}
