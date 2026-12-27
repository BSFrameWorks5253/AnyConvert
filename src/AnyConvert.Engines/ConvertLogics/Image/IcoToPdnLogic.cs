using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → Paint.NET (PDN).</summary>
public sealed class IcoToPdnLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to Paint.NET (PDN)";
}
