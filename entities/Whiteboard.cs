using CSProject.gui;
using CSProject.shaders;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace CSProject.entities
{
    internal class Whiteboard : Entity
    {
        private Player player;
        private TransitionManager transition;
        private Map destination;
        private GUIObject interactGUI;
        public Whiteboard(Vector3 pos, Player player, TransitionManager transition, Map destination, GUIObject interactGUI) : base(pos, Toolbox.models["whiteboard"], (EntityShader)Toolbox.shaders["whiteboard"])
        {
            this.destination = destination;
            this.transition = transition;
            this.player = player;
            scale = new Vector3(8, 6, 1);
            this.interactGUI = interactGUI;
        }
        public override void uploadShaderVars()
        {
            float blend = 0f;
            float dist = Vector2.Distance(new Vector2(player.position.X, player.position.Z), new Vector2(position.X,position.Y))/2f;
            if (dist < 6f)
            {
                float t = 1f - (dist / 6f);
                blend = MathF.Min(1f,t*2f);
            }
            ((WhiteboardShader)shaderProgram).blend = blend;
        }
        Vector3 compVec = new Vector3(1, 0, 1);
        public override void Tick()
        {
            if (Vector3.Distance(position*compVec, player.position * compVec) < 5f)
            {
                interactGUI.visible = true;
                if (Keyboard.getKey(Keys.E))
                {
                    transition.Transition(TransitionType.WAVE, destination);
                }
            }
        }
    }
}
