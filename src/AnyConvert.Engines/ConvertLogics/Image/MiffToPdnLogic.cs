using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → Paint.NET (PDN).</summary>
public sealed class MiffToPdnLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to Paint.NET (PDN)";
}
