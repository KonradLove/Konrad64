using CSProject.gui;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace CSProject.entities
{
    internal class SignEntity : Entity
    {
        public Dialogue dialogue;
        private GUIDialogue dialogueGUI;
        private Player player;
        private GUIObject interactGUI;
        public SignEntity(Vector3 position, Dialogue dialogue, GUIDialogue dialogueGUI, Player player, GUIObject interactGUI) : base(position, Toolbox.models["sign"])
        {
            this.dialogue = dialogue;
            scale = Vector3.One * 2f;
            this.dialogueGUI = dialogueGUI;
            this.player = player;
            this.interactGUI = interactGUI;
            hasCollisions = true;
        }

        public override void Tick()
        {
            if (Vector3.Distance(position, player.position) < 5f && !dialogueGUI.visible)
            {
                interactGUI.visible = true;
                if (Keyboard.getKey(Keys.E))
                {
                    dialogueGUI.displayDialogue(dialogue);
                }
            }
        }

    }
}
