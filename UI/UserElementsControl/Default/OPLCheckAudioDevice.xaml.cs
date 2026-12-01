using LibraryIEL.CORE.Animation;
using OperPageLes.CORE.Struct;
using System.Windows;
using System.Windows.Media;
using OPRES = OperPageLes.Properties.Resources;

namespace OperPageLes.UI.UserElementsControl.Default
{
    /// <summary>
    /// Логика взаимодействия для OPLCheckAudioDevice.xaml
    /// </summary>
    public partial class OPLCheckAudioDevice : System.Windows.Controls.UserControl
    {
        #region Properties

        #region Content
        /// <summary>
        /// Данные конкретного свойства
        /// </summary>
        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.Register("Source", typeof(ImageSource), typeof(OPLCheckAudioDevice),
                new(
                    (sender, e) =>
                    {
                        ((OPLCheckAudioDevice)sender).ImageBrushIcon.ImageSource = (ImageSource)e.NewValue;
                    }));

        /// <summary>
        /// Иконка активности
        /// </summary>
        public ImageSource Source
        {
            get => (ImageSource)GetValue(SourceProperty);
            set => SetValue(SourceProperty, value);
        }
        #endregion

        #region Text
        /// <summary>
        /// Данные конкретного свойства
        /// </summary>
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(OPLCheckAudioDevice),
                new(
                    (sender, e) =>
                    {
                        ((OPLCheckAudioDevice)sender).DeviceButton.Text = (string)e.NewValue;
                    }));

        /// <summary>
        /// Текст маименования аудио девайса
        /// </summary>
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }
        #endregion

        #endregion

        /// <summary>
        /// Текущий индекс аудио девайса
        /// </summary>
        internal int IndexCurrentDevice;

        /// <summary>
        /// Свойство данных активации
        /// </summary>
        private bool _Activate;

        /// <summary>
        /// Состояние активации элемента
        /// </summary>
        public bool Activate
        {
            get => _Activate;
            set
            {
                if (_Activate == value) return;
                ManagerAnimation.AnimateTakingZeroTo(ImageBrushIcon, ImageBrush.OpacityProperty,
                        value ? 1d : 0d, TimeSpan.FromMilliseconds(600d));
                ManagerAnimation.AnimateTakingZeroTo(BorderActive, WidthProperty,
                    value ? 20d : 0d, TimeSpan.FromMilliseconds(500d));
                ManagerAnimation.AnimateTakingZeroTo(BorderActive, HeightProperty,
                    value ? 20d : 0d, TimeSpan.FromMilliseconds(500d));
                _Activate = value;
            }
        }

        public OPLCheckAudioDevice()
        {
            InitializeComponent();
            //DeviceButton.Palette = App.CurrentApp.ActiveThemeApplication[PaletteEnum.Tangerine];
            DeviceButton.Text = "Неизвестный";
            //DeviceButton.BasicActivate += (sender, e) => OnActivateMouseLeft?.Invoke(this, e);
            //DeviceButton.AdditionalActivate += (sender, e) => OnActivateMouseRight?.Invoke(this, e);
            ImageBrushIcon.Opacity = 0d;
            ImageBrushIcon.ImageSource = StructDirectoryResources.GetResourceBitmap(nameof(OPRES.Check));
            BorderActive.Width = 0d;
            BorderActive.Height = 0d;
            BorderActive.BorderBrush = DeviceButton.SourceBorderBrush.SourceBrush;
            Activate = false;
        }
    }
}
