using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → Paint.NET (PDN).</summary>
public sealed class SgiToPdnLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to Paint.NET (PDN)";
}
