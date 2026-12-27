using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → MIFF.</summary>
public sealed class CurToMiffLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to MIFF";
}
