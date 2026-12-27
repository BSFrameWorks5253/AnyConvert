using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → TAR.GZ.</summary>
public sealed class TzstToTgzLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to TAR.GZ";
}
