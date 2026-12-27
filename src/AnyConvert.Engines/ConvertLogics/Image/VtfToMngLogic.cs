using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → MNG.</summary>
public sealed class VtfToMngLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to MNG";
}
