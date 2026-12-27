using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for glTF → OBJ.</summary>
public sealed class GltfToObjLogic : ConversionPairLogicBase
{
    public override string From => "gltf";
    public override string To => "obj";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "glTF to OBJ";
}
