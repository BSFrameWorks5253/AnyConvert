using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → Valve Texture (VTF).</summary>
public sealed class QoiToVtfLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to Valve Texture (VTF)";
}
