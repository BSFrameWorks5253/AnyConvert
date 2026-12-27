using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → Paint.NET (PDN).</summary>
public sealed class WbmpToPdnLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to Paint.NET (PDN)";
}
