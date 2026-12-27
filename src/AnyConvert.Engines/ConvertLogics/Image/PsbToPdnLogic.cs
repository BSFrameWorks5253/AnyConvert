using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → Paint.NET (PDN).</summary>
public sealed class PsbToPdnLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to Paint.NET (PDN)";
}
