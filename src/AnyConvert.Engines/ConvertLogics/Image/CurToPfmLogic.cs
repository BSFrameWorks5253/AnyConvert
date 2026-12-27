using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → PFM.</summary>
public sealed class CurToPfmLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to PFM";
}
