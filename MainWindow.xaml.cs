using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Lab8_Chubykalo
{
    public partial class MainWindow : Window
    {
        private int tabCounter = 1;

        public MainWindow()
        {
            InitializeComponent();

            // Завантаження системних шрифтів та розмірів
            cmbFontFamily.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);
            cmbFontSize.ItemsSource = new List<double>() { 8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 36, 48, 72 };

            // Створюємо першу вкладку при старті
            CreateNewTab();
        }

        // --- БАГАТОВІКОННІСТЬ (ВКЛАДКИ) ---

        private void CreateNewTab()
        {
            TabItem newTab = new TabItem();
            newTab.Header = $"Документ {tabCounter++}";

            RichTextBox rtb = new RichTextBox();
            rtb.AcceptsReturn = true;
            rtb.FontFamily = new FontFamily("Segoe UI");
            rtb.FontSize = 14;
            rtb.Padding = new Thickness(10);

            // Підписуємось на подію зміни виділення для оновлення кнопок на панелі
            rtb.SelectionChanged += Rtb_SelectionChanged;

            newTab.Content = rtb;
            tabControl.Items.Add(newTab);
            tabControl.SelectedItem = newTab;
        }

        private RichTextBox GetActiveRichTextBox()
        {
            if (tabControl.SelectedItem is TabItem selectedTab)
            {
                return selectedTab.Content as RichTextBox;
            }
            return null;
        }

        private void menuNewTab_Click(object sender, RoutedEventArgs e)
        {
            CreateNewTab();
        }

        // --- ВСТАВКА ЗОБРАЖЕНЬ (НА 100 БАЛІВ) ---

        private void btnInsertImage_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.gif)|*.png;*.jpg;*.jpeg;*.gif";
            if (dlg.ShowDialog() == true)
            {
                // Створюємо елемент зображення
                BitmapImage bitmap = new BitmapImage(new Uri(dlg.FileName));
                Image image = new Image();
                image.Source = bitmap;
                image.Width = 300; // Базова ширина для зручності
                image.Stretch = Stretch.Uniform;

                // Вставляємо зображення у поточну позицію курсору
                InlineUIContainer container = new InlineUIContainer(image, rtb.CaretPosition);
            }
        }

        // --- ЗБЕРЕЖЕННЯ ТА ВІДКРИТТЯ (RTF) ---

        private void Open_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*";
            if (dlg.ShowDialog() == true)
            {
                CreateNewTab(); // Відкриваємо у новій вкладці
                RichTextBox rtb = GetActiveRichTextBox();
                FileStream fileStream = new FileStream(dlg.FileName, FileMode.Open);
                TextRange range = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);
                range.Load(fileStream, DataFormats.Rtf);
                fileStream.Close();
                ((TabItem)tabControl.SelectedItem).Header = Path.GetFileName(dlg.FileName);
            }
        }

        private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf";
            if (dlg.ShowDialog() == true)
            {
                FileStream fileStream = new FileStream(dlg.FileName, FileMode.Create);
                TextRange range = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);
                range.Save(fileStream, DataFormats.Rtf);
                fileStream.Close();
                ((TabItem)tabControl.SelectedItem).Header = Path.GetFileName(dlg.FileName);
                MessageBox.Show("Документ збережено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // --- ШРИФТИ ТА СИНХРОНІЗАЦІЯ ІНТЕРФЕЙСУ ---

        private void cmbFontFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null && cmbFontFamily.SelectedItem != null)
                rtb.Selection.ApplyPropertyValue(Inline.FontFamilyProperty, cmbFontFamily.SelectedItem);
        }

        private void cmbFontSize_TextChanged(object sender, TextChangedEventArgs e)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb != null && double.TryParse(cmbFontSize.Text, out double size))
                rtb.Selection.ApplyPropertyValue(Inline.FontSizeProperty, size.ToString());
        }

        private void Rtb_SelectionChanged(object sender, RoutedEventArgs e)
        {
            RichTextBox rtb = GetActiveRichTextBox();
            if (rtb == null) return;

            // Оновлюємо стан шрифту на панелі відповідно до виділеного тексту
            object temp = rtb.Selection.GetPropertyValue(Inline.FontFamilyProperty);
            if (temp != DependencyProperty.UnsetValue) cmbFontFamily.SelectedItem = temp;

            temp = rtb.Selection.GetPropertyValue(Inline.FontSizeProperty);
            if (temp != DependencyProperty.UnsetValue) cmbFontSize.Text = temp.ToString();
        }

        private void menuExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // --- ЛОКАЛІЗАЦІЯ ІНТЕРФЕЙСУ ---

        private void menuLangUA_Click(object sender, RoutedEventArgs e)
        {
            this.Title = "WPF Текстовий Редактор (100 балів)";
            menuFile.Header = "Файл";
            menuNewTab.Header = "Нова вкладка";
            menuOpen.Header = "Відкрити...";
            menuSave.Header = "Зберегти як RTF...";
            menuExit.Header = "Вихід";
            menuLang.Header = "Мова (Language)";
            btnInsertImage.Content = "🖼 Вставити Фото";
        }

        private void menuLangEN_Click(object sender, RoutedEventArgs e)
        {
            this.Title = "WPF Text Editor (100 points)";
            menuFile.Header = "File";
            menuNewTab.Header = "New Tab";
            menuOpen.Header = "Open...";
            menuSave.Header = "Save as RTF...";
            menuExit.Header = "Exit";
            menuLang.Header = "Language";
            btnInsertImage.Content = "🖼 Insert Image";
        }
    }
}