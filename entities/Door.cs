using CSProject.gui;
using CSProject.scenes;
using OpenTK.Mathematics;

namespace CSProject.entities
{
    internal class Door : ComplexEntity
    {
        private bool open=false;
        private GUIObject interactGUI;
        private TransitionManager transitionManager;
        private Map? destination;
        private string mapName;
        private Player player;
        private SceneManager sceneManager;
        public Door(Vector3 position, SceneManager sceneManager, string map) : base(new SubEntity[] { new SubEntity(Toolbox.models["door"]), new SubEntity(Toolbox.models["doorframe"]) }, position)
        {
            this.sceneManager = sceneManager;
            scale *= 2f;
            mapName = map;
        }
        Vector3 compVec = new Vector3(1, 0, 1);
        private float speed = 5f;
        public override void Init(EntityManager entities)
        {
            base.Init(entities);
            if(sceneManager.scene == null)
            {
                Destroy();
                return;
            }
            destination = Toolbox.maps[mapName];
            GameScene gameScene = (GameScene)sceneManager.scene;
            player = gameScene.player;
            transitionManager = gameScene.transitionManager;
            interactGUI = gameScene.interactObj;
        }
        public override void Tick()
        {
            open = Vector3.Distance(player.position * compVec, position * compVec)<5f;
            if (!open)
            {
                if (subEntities[0].rotation.Y < 0f)
                {
                    subEntities[0].rotation.Y += Time.deltaTime * speed;
                    if (subEntities[0].rotation.Y >= 0f)
                    {
                        subEntities[0].rotation.Y = 0f;
                    }
                }
            }
            else
            {
                if (subEntities[0].rotation.Y > -MathF.PI/2f)
                {
                    subEntities[0].rotation.Y -= Time.deltaTime * speed;
                    if (subEntities[0].rotation.Y <= -MathF.PI / 2f)
                    {
                        subEntities[0].rotation.Y = -MathF.PI / 2f;
                    }
                }
                if (destination == null) return;
                interactGUI.visible = true;
                if (Keyboard.getKey(OpenTK.Windowing.GraphicsLibraryFramework.Keys.E))
                {
                    transitionManager.Transition(TransitionType.SWEEP, destination);
                }
            }
        }
    }
}
