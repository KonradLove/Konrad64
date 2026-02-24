using CSProject.entities;
using OpenTK.Mathematics;
using System.Diagnostics.SymbolStore;

namespace CSProject.shaders
{
    internal class WhiteboardShader : EntityShader
    {
        UniformFloat timeU;
        UniformFloat blendU;
        public WhiteboardShader(Camera cam) : base(cam,"whiteboard")
        {
            timeU = new UniformFloat("time", shaderHandle);
            blendU = new UniformFloat("blendEffect", shaderHandle);
        }
        public float blend;
        public override void uploadUniforms()
        {
            timeU.upload(Time.time);
            blendU.upload(blend);
            base.uploadUniforms();
        }
    }
}
