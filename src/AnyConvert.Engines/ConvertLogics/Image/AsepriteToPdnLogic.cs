using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → Paint.NET (PDN).</summary>
public sealed class AsepriteToPdnLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to Paint.NET (PDN)";
}
