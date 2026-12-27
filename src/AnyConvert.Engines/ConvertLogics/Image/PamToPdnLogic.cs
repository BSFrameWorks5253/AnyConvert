using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → Paint.NET (PDN).</summary>
public sealed class PamToPdnLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to Paint.NET (PDN)";
}
