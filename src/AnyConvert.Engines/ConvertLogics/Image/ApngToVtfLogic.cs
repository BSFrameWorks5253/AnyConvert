using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → Valve Texture (VTF).</summary>
public sealed class ApngToVtfLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to Valve Texture (VTF)";
}
