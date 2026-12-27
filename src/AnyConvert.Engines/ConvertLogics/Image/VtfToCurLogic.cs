using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → CUR.</summary>
public sealed class VtfToCurLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to CUR";
}
