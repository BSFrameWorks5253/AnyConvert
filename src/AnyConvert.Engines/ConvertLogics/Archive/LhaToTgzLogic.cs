using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → TAR.GZ.</summary>
public sealed class LhaToTgzLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to TAR.GZ";
}
