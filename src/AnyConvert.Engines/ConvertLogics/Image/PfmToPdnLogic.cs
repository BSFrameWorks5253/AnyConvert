using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → Paint.NET (PDN).</summary>
public sealed class PfmToPdnLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to Paint.NET (PDN)";
}
