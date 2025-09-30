using CommunityToolkit.Mvvm.Input;
using kep.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kep.ViewModel
{
    public class KepViewModel : ViewModelBase
    {
        private KepModel _model;

        private int _width;
        private int _height;
        private string _pictureSize;

        public int Width
        {
            get { return _width; }
            set
            {
                if (_width != value)
                {
                    _width = value;
                    OnPropertyChanged(nameof(Width));
                }
            }
        }
        public int Height
        {
            get { return _height; }
            set
            {
                if (_height != value)
                {
                    _height = value;
                    OnPropertyChanged(nameof(Height));
                }
            }
        }
        public string PictureSize
        {
            get { return _pictureSize; }
            set
            {
                if (_pictureSize != value)
                {
                    _pictureSize = value;
                    OnPropertyChanged(nameof(PictureSize));
                }
            }
        }

        public string ImgSrc { get; set; }

        public KepViewModel(KepModel model)
        {
            _model = model;
            _model.ImgSizeChanged += ImgSizeChanged;
            Height = 50;
            Width = 50;
            PictureSize = "";
            ImgSrc = "doggy.png";
        }

        private void ImgSizeChanged(object sender, ImgEventArgs e)
        {
            Width = e.Width;
            Height = e.Height;
            PictureSize = e.ImgSize;
        }
    }
}
