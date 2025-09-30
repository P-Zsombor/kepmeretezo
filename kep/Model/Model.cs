using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kep.Model
{
    public class KepModel
    {
        private int _width;
        private int _height;
        private string _imgSize;

        public event EventHandler<ImgEventArgs> ImgSizeChanged;

        public KepModel()
        {
            _width = 0;
            _height = 0;
            _imgSize = "";
        }

        public void OnImgSizeChanged()
        {
            ImgSizeChanged.Invoke(this, new ImgEventArgs(_width, _height, _imgSize));
        }

        public void SetHeight(int height)
        {
            if (height < 0)
            {
                _height = height;
                SetImgSize();
            }
        }

        public void SetWidth(int width)
        {
            if (width < 0)
            {
                _width = width;
                SetImgSize();
            }
        }

        public void SetImgSize()
        {
            if (_height <= 75 && _width <= 75) _imgSize = "Small";
            else if (_height <= 100 && _width <= 100) _imgSize = "Medium";
            else _imgSize = "Large";
        }
    }
}
