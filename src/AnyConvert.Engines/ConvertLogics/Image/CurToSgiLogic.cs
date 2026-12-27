using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → SGI.</summary>
public sealed class CurToSgiLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to SGI";
}
