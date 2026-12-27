using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → Paint.NET (PDN).</summary>
public sealed class PcxToPdnLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to Paint.NET (PDN)";
}
