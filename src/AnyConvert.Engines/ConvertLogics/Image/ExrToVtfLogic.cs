using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → Valve Texture (VTF).</summary>
public sealed class ExrToVtfLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to Valve Texture (VTF)";
}
