using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → Paint.NET (PDN).</summary>
public sealed class HeicToPdnLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to Paint.NET (PDN)";
}
