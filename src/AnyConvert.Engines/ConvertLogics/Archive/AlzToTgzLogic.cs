using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → TAR.GZ.</summary>
public sealed class AlzToTgzLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to TAR.GZ";
}
