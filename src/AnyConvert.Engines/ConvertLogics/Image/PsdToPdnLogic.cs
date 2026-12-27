using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → Paint.NET (PDN).</summary>
public sealed class PsdToPdnLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to Paint.NET (PDN)";
}
