using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → Paint.NET (PDN).</summary>
public sealed class ExeToPdnLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to Paint.NET (PDN)";
}
