using LibraryIEL.CORE.Animation;
using OperPageLes.UI.UserElementsControl.Default;
using OPLAPI.CORE.Language;
using System.Windows;
using System.Windows.Controls;

namespace OperPageLes.UI.Pages.ActionPanel
{
    /// <summary>
    /// Логика взаимодействия для PageLanguageController.xaml
    /// </summary>
    public partial class PageLanguageController : Page
    {
        /// <summary>
        /// Визуальный массив данных языковых переводов
        /// </summary>
        private StackPanel StackVisualLanguages;

        /// <summary>
        /// Визуальный объект активного языкового перевода
        /// </summary>
        private OPLLanguageButton? ActiveLanguageButton;

        public PageLanguageController()
        {
            InitializeComponent();
            StackVisualLanguages = new()
            {
                Orientation = System.Windows.Controls.Orientation.Vertical,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new(3d),
            };
            LanguagesScrollController.Content = StackVisualLanguages;
            TextBlockUpdateInfo.Opacity = 0d;
        }

        /// <summary>
        /// Обновить отображение списка языковых переводов
        /// </summary>
        /// <remarks>
        /// Обновляет и список установленных языковых переводов, и отображение списка
        /// </remarks>
        internal async Task UpdateListLanguages()
        {
            LanguagesScrollController.IsEnabled = false;
            ManagerAnimation.AnimateTakingZeroTo(TextBlockUpdateInfo, OpacityProperty,
                1d, TimeSpan.FromMilliseconds(300d));
            ManagerAnimation.AnimateTakingZeroTo(StackVisualLanguages, OpacityProperty,
                0d, TimeSpan.FromMilliseconds(500d));
            Lang.UpdateListLanguages();
            await Task.Delay(500);
            int i;
            OPLLanguageButton Button;
            for (i = 0; i < Lang.InstalledLanguages.Length; i++)
            {
                if (i >= StackVisualLanguages.Children.Count)
                {
                    Button = InicializeButtonLanguage(Lang.InstalledLanguages[i]);
                    StackVisualLanguages.Children.Add(Button);
                }
                else
                {
                    Button = (OPLLanguageButton)StackVisualLanguages.Children[i];
                    Button.DataContext = Lang.InstalledLanguages[i];
                }
                if (Lang.InstalledLanguages[i].Config.Locate.Equals(Lang.ActiveLang.Config.Locate))
                    ChangeVisualActiveLanguage(Button);
            }
            if (i < StackVisualLanguages.Children.Count)
                StackVisualLanguages.Children.RemoveRange(i + 1, StackVisualLanguages.Children.Count - i);
            LanguagesScrollController.IsEnabled = true;
            ManagerAnimation.AnimateTakingZeroTo(TextBlockUpdateInfo, OpacityProperty,
                0d, TimeSpan.FromMilliseconds(300d));
            ManagerAnimation.AnimateTakingZeroTo(StackVisualLanguages, OpacityProperty,
                1d, TimeSpan.FromMilliseconds(1100d));
        }

        /// <summary>
        /// Создать новый объект кнопки языкового перевода
        /// </summary>
        /// <param name="SourceInfo">Данные о языковом переводе</param>
        private OPLLanguageButton InicializeButtonLanguage(LangInfo SourceInfo)
        {
            OPLLanguageButton NewButton = new()
            {
                DataContext = SourceInfo,
                //Palette = App.CurrentApp.ActiveThemeApplication[PaletteEnum.PlumCrayola],
                CornerRadius = new(6d),
                Margin = new(5d),
            };
            NewButton.MouseLeftButtonUp += (sender, e) =>
            {
                OPLLanguageButton Button = (OPLLanguageButton)sender;
                Lang.UpdateLang(Button.DataContext);
                ChangeVisualActiveLanguage(Button);
            };
            return NewButton;
        }

        /// <summary>
        /// Изменить активную кнопку языкового перевода
        /// </summary>
        /// <param name="NewActiveLangButton">Новая активная кнопка</param>
        private void ChangeVisualActiveLanguage(in OPLLanguageButton NewActiveLangButton)
        {
            ActiveLanguageButton?.SourceBackground.UsedState = false;
            NewActiveLangButton.SourceBackground.UsedState = true;
            ActiveLanguageButton = NewActiveLangButton;
        }
    }
}
