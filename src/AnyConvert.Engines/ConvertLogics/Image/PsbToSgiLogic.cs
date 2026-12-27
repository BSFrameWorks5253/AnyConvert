using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → SGI.</summary>
public sealed class PsbToSgiLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to SGI";
}
