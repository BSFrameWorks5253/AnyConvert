using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → AVIF.</summary>
public sealed class CurToAvifLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to AVIF";
}
