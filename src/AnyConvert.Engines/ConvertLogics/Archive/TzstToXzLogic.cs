using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → XZ.</summary>
public sealed class TzstToXzLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to XZ";
}
