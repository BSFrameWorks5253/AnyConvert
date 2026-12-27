using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → Valve Texture (VTF).</summary>
public sealed class PsdToVtfLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to Valve Texture (VTF)";
}
