using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tema4
{
    public class Game : GameWindow
    {
        KeyboardState input;
        KeyboardState last;
        Axes axe;
        Camera3DIsometric camera;
        Grid grid;
        Obiect cub;
        Randomizer randomizer = new Randomizer();
        float gravitySpeed = 0.1f;
        float ySpeed = 0.0f;
        List<Obiect> obiectlst;

        public Game(int width, int height, string title) : base(width, height, GraphicsMode.Default, title)
        { 
            VSync = VSyncMode.On;
        }

       
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);

            GL.Hint(HintTarget.PolygonSmoothHint, HintMode.DontCare);
            axe = new Axes();
            axe.setXaxis(new Vector3(75, 0, 0));
            axe.setYaxis(new Vector3(0, 75, 0));
            axe.setZaxis(new Vector3(0, 0, 75));
            camera = new Camera3DIsometric(40, 40, 40, 0, 0, 0, 0, 1, 0);
            grid = new Grid();
            cub = new Obiect();
            cub.setScale(10);


            obiectlst = new List<Obiect>(); 

        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            GL.ClearColor(Color.LightBlue);

            GL.Viewport(0, 0, this.Width, this.Height);

            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, (float)this.Width/(float)this.Height,1,255);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref perspective);

            camera.SetCameraPos();

        }

       

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
           
            input = Keyboard.GetState();
            // in fiecare cadru actualizam pozitia cuburilor aplicandu-le gravitatie
            for (int i = 0; i < obiectlst.Count; i++)
            {
                obiectlst[i].ApplyGravity();
            }

            if (input.IsKeyDown(Key.Escape))
            {
                Exit();
            }
            if (input.IsKeyDown(Key.H))
            {
                Console.Clear();
                help();
                return;
            }
            if (input.IsKeyDown(Key.A) || input.IsKeyDown(Key.Left)) {
                camera.MoveLeft();
                return;
            }
            if (input.IsKeyDown(Key.S) || input.IsKeyDown(Key.Down))
            {
                camera.MoveDown();
                return;
            }
            if (input.IsKeyDown(Key.W) || input.IsKeyDown(Key.Up))
            {
                camera.MoveForward();
                return;
            }
            if (input.IsKeyDown(Key.D) || input.IsKeyDown(Key.Right))
            {
                camera.MoveRight();
                return;
            }

            // la apasarea tastei C se creeaza un nou Cub cu proprietati random si se adauga in lista de cuburi
            if (input.IsKeyDown(Key.C)  && last != input) { 
                Obiect new_obj = new Obiect();
                new_obj.setScale(randomizer.RandomInt(1,2));
                new_obj.Translate(new Vector3(randomizer.RandomInt(5,10), randomizer.RandomInt(15,30), randomizer.RandomInt(5, 10)));
                new_obj.setColor(randomizer.RandomColor());
                obiectlst.Add(new_obj);
                

            }
           
            last = input;
       

        }
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            
            base.OnRenderFrame(e);

           
            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Clear(ClearBufferMask.DepthBufferBit);
            axe.Draw();
            grid.Draw();
            // cub.Draw();
            // desenam toate cuburile din lista
            for (int i = 0; i < obiectlst.Count; i++) { 
                obiectlst[i].Draw();
            }
           


            SwapBuffers();
        }


        void help()
        {

            Console.WriteLine("Controls:"); 
            Console.WriteLine("W A S D - controale de miscare pentru SUS  STANGA JOS DREAPTA"); 
            Console.WriteLine("C - Generarea unui Cub"); 
            Console.WriteLine("ESC - iesire din program"); 
            


        }


    }
}
