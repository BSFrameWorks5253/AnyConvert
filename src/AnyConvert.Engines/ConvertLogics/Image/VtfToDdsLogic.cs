using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → DDS.</summary>
public sealed class VtfToDdsLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to DDS";
}
