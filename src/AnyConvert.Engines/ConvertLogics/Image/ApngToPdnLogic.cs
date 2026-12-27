using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → Paint.NET (PDN).</summary>
public sealed class ApngToPdnLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to Paint.NET (PDN)";
}
