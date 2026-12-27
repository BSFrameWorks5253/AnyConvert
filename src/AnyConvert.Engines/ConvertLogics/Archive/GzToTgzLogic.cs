using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → TAR.GZ.</summary>
public sealed class GzToTgzLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to TAR.GZ";
}
