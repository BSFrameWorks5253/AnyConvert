using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → PCX.</summary>
public sealed class CurToPcxLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to PCX";
}
