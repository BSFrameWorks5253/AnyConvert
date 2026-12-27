using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → Valve Texture (VTF).</summary>
public sealed class CurToVtfLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to Valve Texture (VTF)";
}
