using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → Paint.NET (PDN).</summary>
public sealed class DpxToPdnLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to Paint.NET (PDN)";
}
