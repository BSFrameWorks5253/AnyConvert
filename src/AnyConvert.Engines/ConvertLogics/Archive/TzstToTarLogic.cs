using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → TAR.</summary>
public sealed class TzstToTarLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to TAR";
}
