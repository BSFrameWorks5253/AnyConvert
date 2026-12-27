using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → Paint.NET (PDN).</summary>
public sealed class CurToPdnLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to Paint.NET (PDN)";
}
