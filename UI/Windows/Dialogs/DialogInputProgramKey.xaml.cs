using LibraryIEL.CORE.Animation;
using LibraryPackKey.CORE;
using OperPageLes.CORE.Struct;
using OPLAPI.OIEL.UserElementsControl.Base;
using System.Windows.Input;
using System.Windows.Media;
using OPRES = OperPageLes.Properties.Resources;

namespace OperPageLes.UI.Windows.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для WindowInputProgramKey.xaml
    /// </summary>
    public partial class DialogInputProgramKey : OPLWindowBase
    {
        private StructPack Pack;

        private PackKey? ResultKey = null;

        public DialogInputProgramKey()
        {
            App.LogWriteLine("Инициализация компонентов...");
            InitializeComponent();
            App.LogWriteLine("...Готово");
            Pack = StructPack.NowPack;
            App.LogWriteLine("...1");
            Icon = StructDirectoryResources.GetResourceBitmap(nameof(OPRES.ValidKeyIcon));
            App.LogWriteLine("...2");
            TextBlockPack.Foreground = new SolidColorBrush(Colors.Black);
            IELTextBoxKey.Text = string.Empty;

            IELButtonCopyPack.BasicActivate += (sender, e) =>
            {
                System.Windows.Forms.Clipboard.SetText(TextBlockPack.Text);
                ManagerAnimation.AnimateTakingZeroFromTo(TextBlockPack.Foreground, SolidColorBrush.ColorProperty,
                    System.Windows.Media.Color.FromArgb(255, 0, 255, 0), Colors.Black, TimeSpan.FromMilliseconds(1000d));
            };
            IELButtonUpdatePack.BasicActivate += (sender, e) =>
            {
                Pack = StructPack.NowPack;
                TextBlockPack.Text = Pack.StringPack;
            };
            IELButtonCancel.BasicActivate += (sender, e) =>
            {
                DialogResult Result = System.Windows.Forms.MessageBox.Show(
                    "При отмене ввода ключа приложение закроется.\nВы уперены что хотите выйти?", "Подтверждение действия",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (Result == System.Windows.Forms.DialogResult.Yes) Close();
            };
            IELButtonInput.BasicActivate += (sender, e) =>
            {
                CompleteInputKey();
            };
            IELTextBoxKey.KeyUp += (sender, e) =>
            {
                switch (e.Key)
                {
                    case Key.Enter:
                        CompleteInputKey();
                        break;
                    case Key.Escape:
                        Keyboard.ClearFocus();
                        break;
                }
            };
            App.LogWriteLine("! Инициализация диалога успешна");
        }

        /// <summary>
        /// Открыть окно добавления ключа
        /// </summary>
        /// <returns>Состояние успешности проверки валидности ключа</returns>
        internal PackKey? SetKeyValid()
        {
            TextBlockPack.Text = Pack.StringPack;
            Keyboard.PrimaryDevice.ClearFocus();
            TimeSpan SpanMiddle = TimeSpan.FromSeconds(2.5d);
            ManagerAnimation.AnimateTakingZeroFromTo(this, OpacityProperty,
                0d, 1d, SpanMiddle);
            ManagerAnimation.AnimateTakingZeroFromTo(SourceScaleTransform, ScaleTransform.ScaleXProperty,
                0.1d, 1d, SpanMiddle * 1.6d);
            ManagerAnimation.AnimateTakingZeroFromTo(SourceScaleTransform, ScaleTransform.ScaleYProperty,
                0.1d, 1d, SpanMiddle * 1.6d);
            ManagerAnimation.AnimateTakingZeroFromTo(SourceSkewTransform, SkewTransform.AngleYProperty,
                80d, 0d, SpanMiddle);
            ManagerAnimation.AnimateTakingZeroFromTo(SourceRotateTransform, RotateTransform.AngleProperty,
                -90d, 0d, SpanMiddle / 1.4d);
            App.LogWriteLine("Открытие диалога");
            ShowDialog();
            return ResultKey;
        }

        /// <summary>
        /// Произвести попытку проверки валидности ключа
        /// </summary>
        private void CompleteInputKey()
        {
            try
            {
                ResultKey = PackKey.GenKey(Pack, IELTextBoxKey.Text);
                if (ManagerAnimation.IsEnabled)
                {
                    TimeSpan SpanMiddle = TimeSpan.FromSeconds(1d);
                    ManagerAnimation.AnimateTakingZeroTo(this, OpacityProperty,
                        0d, SpanMiddle);
                    //DoubleAnimation animation = ManagerAnimation.GetCloneAnimationElementFromType<DoubleAnimation>();
                    //animation.Duration = SpanMiddle * 1.1d;
                    //animation.To = 0.1;
                    //animation.FillBehavior = FillBehavior.Stop;
                    //animation.Completed += (sender, e) =>
                    //{
                    //    Close();
                    //};
                    //SourceScaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
                    ManagerAnimation.AnimateTakingZeroTo(SourceScaleTransform, ScaleTransform.ScaleYProperty,
                        0.1d, SpanMiddle * 1.1d);

                    ManagerAnimation.AnimateTakingZeroTo(SourceSkewTransform, SkewTransform.AngleYProperty,
                        -40d, SpanMiddle);

                    ManagerAnimation.AnimateTakingZeroTo(SourceRotateTransform, RotateTransform.AngleProperty,
                        50d, SpanMiddle);
                }
                else
                {
                    Close();
                }
            }
            catch
            {
                Keyboard.ClearFocus();
                IELTextBoxKey.SourceBackground.SetActiveSpecrum(Colors.Red, true);
            }
        }
    }
}
