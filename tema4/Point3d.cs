using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tema4
{
    public class Point3d
    {
        private float x;
        private float y;
        private float z;

        public Point3d(float _x, float _y, float _z)
        {
            this.x = _x;
            this.y = _y;
            this.z = _z;
        }
        public float getX()
        {
            return x;
        }
        public float getY()
        {
            return y;
        }
        public float getZ()
        {
            return z;
        }
        public void setX(float _x) {
            this.x = _x;
        }
        public void setY(float _y)
        {
            this.y = _y;
        }
        public void setZ(float _z)
        {
            this.z = _z;
        }
        public void Modify(float _x, float _y, float _z)
        {
            this.x += _x;
            this.y += _y;
            this.z += _z;
        }
    }
}
