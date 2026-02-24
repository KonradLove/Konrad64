using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.ComponentModel.DataAnnotations;

namespace CSProject.entities
{
    internal class Player : Entity
    {
        //Velocity in the Y axis
        public float velY = 0;

        Vector3 moveVec = new Vector3();

        private bool damaged = false;
        private float damagedTime = -10;

        public int Health { get; private set; } = 4; 

        //Movement speed
        float speed = 20f;
        //Gravity in units/second^2
        float gravity = 2f;

        //Is the player on the ground?
        bool grounded = false;
        //How high does the player jump?
        float jumpPower = 0.7f;

        //Need this to move the camera around!
        MouseState mouse;
        Camera cam;

        //Input system stuff, just setting up the axes for moving the player and camera
        InputSystem input = new InputSystem();
        InputAxis MOVE = new InputAxis(Keys.D,Keys.A,Keys.S,Keys.W);
        MapManager map;
        public Player(Vector3 position, IRenderable model, Camera cam, MouseState mouse, MapManager map) : base(position, model)
        {
            this.cam = cam;
            this.mouse = mouse;
            cam.rotation.X = 0.15f;
            input.axes.Add(MOVE);
            this.map = map;
        }

        //Some variables for the rotation interpolation
        float targetY;
        private Triangle lastHitTriangle;
        private float timeFalling = 0f;
        public override void Tick()
        {
            
            //Some movement code
            Vector2 mv = MOVE.getVec2();
            if(mv.Length>0.1f)
                mv.Normalize();

            //rotation.X = mv.Y * 0.4f;

            //Should move
            moveVec.X = speed * Time.deltaTime * MathF.Sin(cam.rotation.Y) * mv.Y;
            moveVec.Z = speed * Time.deltaTime * -MathF.Cos(cam.rotation.Y) * mv.Y;

            moveVec.Y = 0;
            moveVec.X += speed * Time.deltaTime * MathF.Sin(cam.rotation.Y-MathF.PI/2f) * mv.X;
            moveVec.Z += speed * Time.deltaTime * -MathF.Cos(cam.rotation.Y - MathF.PI / 2f) * mv.X;

            MoveResult result = map.map.tryMove(position, moveVec, 0.5f);
            lastHitTriangle = result.triangle;
            Vector3 newPos = result.pos;

            /*if (result.hit)
            {
                Triangle t = result.triangle;
                result = map.tryMove(position, new Vector3(t.normal.Z, t.normal.Y, -t.normal.X)*Time.deltaTime);
                newPos = result.pos;
            }*/

            position.X = newPos.X;
            position.Y = newPos.Y;
            position.Z = newPos.Z;

            //Player under the temporary ground?
            if (grounded)
            {
                //Let the player jump
                if (Keyboard.getKey(Keys.Space))
                {
                    timeFalling = 20f;
                    grounded = false;
                    velY = jumpPower;
                }
            }
            moveVec.X=0;
            moveVec.Z=0;
            moveVec.Y = -gravity * Time.deltaTime;
            //Player should be falling!
            if (!grounded)
            {
                moveVec.Y += velY;
                velY -= gravity * Time.deltaTime;
                if (velY < -1) velY = -1;
            }
            else if(mv.Length>0.5f)
            {
                moveVec.Y *= 7f;
            }
            else
            {
                moveVec.Y = 0f;
            }
            if(moveVec.Y != 0)
            {
                result = map.map.tryMove(position, moveVec, 0.5f);
                
                position = result.pos;
                if (result.hit) {
                    velY = 0;
                }
                
            }
            result = map.map.sphereHitsMap(position, 0.7f, true);
            grounded = result.hit;
            if (!grounded) timeFalling += Time.deltaTime;
            else timeFalling = 0;
            updateCamera();

            if (mv.Length > 0.1f)
            {
                float angle = MathF.Atan2(mv.Y, mv.X);
                targetY = -cam.rotation.Y - angle - MathF.PI/2f;
                rotation.Y = (rotation.Y + targetY) / 2f;
            }
            if (grounded)
            {
                if (mv.Length > 0.1f)
                    scale.Y = MathF.Sin(Time.time * 10f) / 20f + 0.95f;
                else
                    scale.Y = (scale.Y + 1f) / 2f;
            }
            else if(timeFalling > 0.1f)
            {
                scale.Y = MathF.Max(1.1f,(velY*2f)/7f+1.1f);
            }

            //damage stuff
            damaged = Time.time - damagedTime < 1f;
            flicker += Time.deltaTime * 20f;
            
            if(flicker > 1f)
            {
                flicker = 0f;
                if (damaged)
                {
                    displayFlicker = !displayFlicker;
                    opacity = displayFlicker ? 0.9f : 0.2f;
                }
                else
                {
                    opacity = 1f;
                }
            }


            input.updateInputs();
        }
        private bool displayFlicker;
        private float flicker = 0f;

        float camAngle = 0;
        float camDistance = 4f;
        float camSpeed = 0.1f;

        public void Damage(int damage)
        {
            if (damaged) return;
            Health -= damage;
            damagedTime = Time.time;
            damaged = true;
        }

        //Update the cameras position
        void updateCamera()
        {
            
            Vector2 mv = mouse.Delta * camSpeed;

            camAngle += mv.X * 0.1f;

            cam.rotation.Y = camAngle-MathF.PI/2f;
            Vector3 dir = new Vector3(MathF.Cos(camAngle), 0f, MathF.Sin(camAngle));
            //cam.position.X = MathF.Cos(camAngle)* camDistance + position.X;
            //cam.position.Z = MathF.Sin(camAngle)* camDistance + position.Z;
            //cam.position.Y = position.Y + 5.5f;
            cam.position = map.map.tryMoveRay(new Vector3(position.X, position.Y + 5.5f, position.Z), dir, camDistance);
            camDistance -= mouse.ScrollDelta.Y;
        }
    }
}
