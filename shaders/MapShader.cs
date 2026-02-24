using OpenTK.Mathematics;
using SFML.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProject.shaders
{
    internal class MapShader : ShaderProgram
    {
        UniformMatrix4 projectionU;
        UniformMatrix4 viewU;
        UniformFloat sizeU;
        Camera cam;
        public MapShader(Camera cam) : base("map")
        {
            this.cam = cam;
            projectionU = new UniformMatrix4("projection", shaderHandle);
            viewU = new UniformMatrix4("view", shaderHandle);
            sizeU = new UniformFloat("size", shaderHandle);
        }
        public Map? currentMap;
        bool firstTime = true;
        public override void uploadUniforms()
        {
            if (currentMap == null) return;

            viewU.upload(cam.viewMatrix);
            sizeU.upload(currentMap.scale);
            if (cam.dirty || firstTime)
            {
                firstTime = false;
                projectionU.upload(cam.generateProjectionMatrix());
            }
        }
    }
}
