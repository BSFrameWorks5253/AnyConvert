using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → TAR.GZ.</summary>
public sealed class ArjToTgzLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to TAR.GZ";
}
