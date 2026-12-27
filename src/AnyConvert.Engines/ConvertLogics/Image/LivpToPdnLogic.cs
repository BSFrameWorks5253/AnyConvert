using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → Paint.NET (PDN).</summary>
public sealed class LivpToPdnLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to Paint.NET (PDN)";
}
