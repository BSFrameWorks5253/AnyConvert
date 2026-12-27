using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → Valve Texture (VTF).</summary>
public sealed class DdsToVtfLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to Valve Texture (VTF)";
}
