using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → TAR.GZ.</summary>
public sealed class TzToTgzLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to TAR.GZ";
}
