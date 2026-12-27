using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for GLB → OBJ.</summary>
public sealed class GlbToObjLogic : ConversionPairLogicBase
{
    public override string From => "glb";
    public override string To => "obj";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "GLB to OBJ";
}
