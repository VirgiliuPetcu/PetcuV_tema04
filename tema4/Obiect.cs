using OpenTK.Graphics.OpenGL;
using OpenTK;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tema4
{
    public class Obiect
    {
        private bool visibility;
        private bool HasMass;
        private Color culoare;
        private List<Vector3> coordlst;
        float deltaTimeLast;
        private const int Gravity_offset = 1;


        public Obiect() { 
        
            visibility = true;
            culoare = Color.Crimson;
            HasMass = true;
            coordlst = new List<Vector3>();
            Vector3 vFBL = new Vector3(0, 0, 0); // Front Bottom Left
            Vector3 vFBR = new Vector3(1, 0, 0); // Front Bottom Right
            Vector3 vFTL = new Vector3(0, 1, 0); // Front Top Left
            Vector3 vFTR = new Vector3(1, 1, 0); // Front Top Right
            Vector3 vBBL = new Vector3(0, 0, 1); // Back Bottom Left
            Vector3 vBBR = new Vector3(1, 0, 1); // Back Bottom Right
            Vector3 vBTL = new Vector3(0, 1, 1); // Back Top Left
            Vector3 vBTR = new Vector3(1, 1, 1); // Back Top Right
            // Front Face
            coordlst.Add(vFBL);
            coordlst.Add(vFBR);
            coordlst.Add(vFTR);
            coordlst.Add(vFTL);

            // Back Face
            coordlst.Add(vBBL);
            coordlst.Add(vBBR);
            coordlst.Add(vBTR);
            coordlst.Add(vBTL);

            // Top Face
            coordlst.Add(vFTL);
            coordlst.Add(vFTR);
            coordlst.Add(vBTR);
            coordlst.Add(vBTL);

            // Bottom Face
            coordlst.Add(vFBL);
            coordlst.Add(vFBR);
            coordlst.Add(vBBR);
            coordlst.Add(vBBL);

            // Left Face
            coordlst.Add(vFBL);
            coordlst.Add(vFTL);
            coordlst.Add(vBTL);
            coordlst.Add(vBBL);

            // Right Face
            coordlst.Add(vFBR);
            coordlst.Add(vFTR);
            coordlst.Add(vBTR);
            coordlst.Add(vBBR);

            // adaugarea fetelor cubului in lista de vertexuri
            //initializam variabila pentru timpul scurs intre cadre
            deltaTimeLast = 0;
            GetDelta(ref deltaTimeLast);




        }

       
        // functie unde se efectueaza translatrea obiectului adica schimbarea pozitiei sale;
        public void Translate(Vector3 vector) {
            for (int i = 0; i < coordlst.Count; i++) {
                coordlst[i] += vector;

            }
        }

        public void Draw() { 
            GL.Color3(culoare);
            GL.Begin(PrimitiveType.QuadStrip);
            
            foreach (Vector3 vec  in coordlst)
            {
                
                GL.Vertex3(vec);
            }
            GL.End();
        }

        // functie pentru simularea vitezei gravitatiei :)
        private float GetDelta(ref float last) {
            int now = DateTime.Now.Millisecond;

            last = (now - last) / 1000.0f;
            return last;
        }

        public void ApplyGravity()
        {
            // daca nu sunt influentat de gravitatie, iesim din functie
            if (HasMass)
            {
                float gravityEffect = Gravity_offset * GetDelta(ref deltaTimeLast);
                Translate(new Vector3(0, -gravityEffect, 0));
            }
            else { return; }
            // daca avem gravitatie vom verifica fiecare vertex pentru a vedea daca exista coliziune cu solul (y=0)
                for (int i = 0; i < coordlst.Count; i++)
                {
                    if (coordlst[i].Y < 0)
                        HasMass = false;
                    return;
                }

         
            
        }


        //fucntie pentru scalarea uniforma a obiectului
        public void setScale(float factor) {
            for (int i = 0; i < coordlst.Count; i++) {
                coordlst[i] = coordlst[i] * factor;
            }

        }
        public void setColor(Color color) {
            culoare = color;
        }

        public void ToggleVisibility() {
            visibility = !visibility;
        }
        public void ToggleGravity() { 
            HasMass = !HasMass; 

        }


    }
}
