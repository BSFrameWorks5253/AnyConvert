using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Source model (MDL) → GLB.</summary>
public sealed class MdlToGlbLogic : ConversionPairLogicBase
{
    public override string From => "mdl";
    public override string To => "glb";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Source model (MDL) to GLB";
}
