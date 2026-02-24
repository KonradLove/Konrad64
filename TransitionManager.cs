using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;
using static OpenTK.Graphics.OpenGL.GL;
using CSProject.shaders;
using OpenTK.Windowing.GraphicsLibraryFramework;
using CSProject.entities;

namespace CSProject
{
    internal enum TransitionType
    {
        WAVE,
        SWEEP
    }
    internal class TransitionManager
    {
        private MapManager mapManager;
        private RawModel square;
        private Map? nextMap;
        private TransitionShader? waveShader;
        private TransitionShader? zoomShader;
        private TransitionType transitionType;
        float blend = 0f;
        private Player player;
        public TransitionManager(MapManager mapManager, Player player)
        {
            this.player = player;
            waveShader = new TransitionShader("wavetransition");
            zoomShader = new TransitionShader("zoomtransition");
            this.mapManager = mapManager;
            square = Loader.loadToVAO(new float[] { -1, 1, -1, -1, 1, 1, 1, -1 }, 2);
        }
        public void Transition(TransitionType type, Map map)
        {
            this.transitionType = type;
            this.nextMap = map;
            this.blend = 0f;
            transitioning = true;
        }
        public void Render()
        {
            TransitionShader? shader = null;
            switch (transitionType)
            {
                case TransitionType.WAVE:
                    shader = waveShader;
                    break;
                case TransitionType.SWEEP:
                    shader = zoomShader;
                    break;
            }
            if (shader == null) return;
            if (blend <= 0f) return;
            shader.bind();
            BindVertexArray(square.vaoID);
            EnableVertexAttribArray(0);
            Enable(EnableCap.Blend);
            BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            Disable(EnableCap.DepthTest);
            shader.blend = blend;
            shader.uploadUniforms();
            DrawArrays(PrimitiveType.TriangleStrip, 0, square.vertexCount);

            Disable(EnableCap.Blend);
            Enable(EnableCap.DepthTest);
            DisableVertexAttribArray(0);
            BindVertexArray(0);
            shader.unbind();
        }
        bool transitioning = false;
        bool shown = false;
        public void Update()
        {
            if(transitioning)
            {
                if (shown)
                {
                    blend -= Time.deltaTime;
                    if(blend <= 0f)
                    {
                        blend = 0f;
                        shown = false;
                        transitioning = false;
                    }
                }
                else
                {
                    blend += Time.deltaTime;
                    if (blend >= 1f)
                    {
                        blend = 1f;
                        shown = true;
                        if (nextMap != null)
                        {
                            mapManager.ChangeMap(nextMap);
                            player.position = nextMap.startPos;
                        }
                    }
                }
                
            }
        }
    }
}
