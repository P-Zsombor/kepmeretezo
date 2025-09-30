using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kep.Model
{
    public class ImgEventArgs
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public string ImgSize { get; private set; }

        public ImgEventArgs(int width, int height, string imgSize)
        {
            Width = width;
            Height = height;
            ImgSize = imgSize;
        }
    }
}
