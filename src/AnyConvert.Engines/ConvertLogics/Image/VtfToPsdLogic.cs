using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → PSD.</summary>
public sealed class VtfToPsdLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to PSD";
}
