using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → Valve Texture (VTF).</summary>
public sealed class PcdToVtfLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to Valve Texture (VTF)";
}
