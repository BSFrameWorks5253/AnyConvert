using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → Paint.NET (PDN).</summary>
public sealed class KraToPdnLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to Paint.NET (PDN)";
}
