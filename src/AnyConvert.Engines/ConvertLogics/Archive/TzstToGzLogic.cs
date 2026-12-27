using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → GZ.</summary>
public sealed class TzstToGzLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to GZ";
}
