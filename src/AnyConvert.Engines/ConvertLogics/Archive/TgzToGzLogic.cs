using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → GZ.</summary>
public sealed class TgzToGzLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to GZ";
}
