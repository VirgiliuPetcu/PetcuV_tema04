using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK;
using OpenTK.Graphics.OpenGL;



namespace tema4
{
    public class Axes
    {

        private Vector3 Xaxis;
        private Vector3 Yaxis;
        private Vector3 Zaxis;
        bool visibility;
        private int AxisLength;
        int line_width;

        public Axes()
        {
            Xaxis = new Vector3(1, 0, 0);
            Yaxis = new Vector3(0, 1, 0);
            Zaxis = new Vector3(0, 0, 1);
            line_width = 1;
            visibility = true;
            AxisLength = 75;
        }


        public void setXaxis(Vector3 _Xaxis)
        {
            this.Xaxis = _Xaxis;
        }
        public void setYaxis(Vector3 _Yaxis)
        {
            this.Yaxis = _Yaxis;
        }
        public void setZaxis(Vector3 _Zaxis)
        {
            this.Zaxis = _Zaxis;
        }


        public void  ToggleVisibility()
        {
            visibility = !visibility;
        }
        public  void Draw()
        {
            // Drawing logic for axes would go here
            if (visibility) {

                GL.LineWidth(line_width);
                GL.Begin(PrimitiveType.Lines);
                GL.Color3(Color.Red);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(Xaxis);
                GL.Color3(Color.Green);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(Yaxis);
                GL.Color3(Color.Blue);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(Zaxis);
                GL.End();
            }
         
        }


    }
}
