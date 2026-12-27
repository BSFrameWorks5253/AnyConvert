using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → Paint.NET (PDN).</summary>
public sealed class IlbmToPdnLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to Paint.NET (PDN)";
}
