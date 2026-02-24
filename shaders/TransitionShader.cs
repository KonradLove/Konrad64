using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProject.shaders
{
    internal class TransitionShader : ShaderProgram
    {
        UniformFloat blendU;
        UniformFloat timeU;
        UniformInteger typeU;
        public TransitionShader(string fragName) : base("transition", fragName)
        {
            blendU = new UniformFloat("blend", shaderHandle);
            timeU = new UniformFloat("time", shaderHandle);
            typeU = new UniformInteger("type", shaderHandle);
        }
        public float blend = 0f;
        public int type;
        public override void uploadUniforms()
        {
            blendU.upload(blend);
            timeU.upload(Time.time);
            typeU.upload(type);
        }

    }
}
