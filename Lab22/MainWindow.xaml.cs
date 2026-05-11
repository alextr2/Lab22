using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Wpftutorialsamples.Rich_text_controls
{
    public partial class Richtexteditorsample : Window
    {
        private string currentLang = "UA";

        public Richtexteditorsample()
        {
            InitializeComponent();

            cmbfontfamily.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);
            cmbfontsize.ItemsSource = new List<double>() { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };

            cmbLanguage.SelectedIndex = 0;
            ApplyLanguage();
        }

        private void ApplyLanguage() // Метод для застосування вибраної мови до інтерфейсу
        {
            if (currentLang == "UA")
            {
                this.Title = "Текстовий редактор";

                btnOpen.ToolTip = "Відкрити";
                btnSave.ToolTip = "Зберегти";
                btnInsertImage.ToolTip = "Додати зображення";

                btnBold.ToolTip = "Жирний";
                btnItalic.ToolTip = "Курсив";
                btnUnderline.ToolTip = "Підкреслений";

                btnAlignLeft.ToolTip = "По лівому краю";
                btnAlignCenter.ToolTip = "По центру";
                btnAlignRight.ToolTip = "По правому краю";

                cmbfontfamily.ToolTip = "Шрифт";
                cmbfontsize.ToolTip = "Розмір шрифту";
                cmbLanguage.ToolTip = "Мова";
            }
            else
            {
                this.Title = "Text Editor";

                btnOpen.ToolTip = "Open";
                btnSave.ToolTip = "Save";
                btnInsertImage.ToolTip = "Insert Image";

                btnBold.ToolTip = "Bold";
                btnItalic.ToolTip = "Italic";
                btnUnderline.ToolTip = "Underline";

                btnAlignLeft.ToolTip = "Align Left";
                btnAlignCenter.ToolTip = "Align Center";
                btnAlignRight.ToolTip = "Align Right";

                cmbfontfamily.ToolTip = "Font";
                cmbfontsize.ToolTip = "Font Size";
                cmbLanguage.ToolTip = "Language";
            }
        }

        private void cmbLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e) // Обробник зміни вибору мови
        {
            if (cmbLanguage.SelectedItem is ComboBoxItem item) // Перевіряємо, чи вибраний елемент є ComboBoxItem
            {
                currentLang = item.Content.ToString();  // Оновлюємо поточну мову на основі вибору користувача
                ApplyLanguage();// Застосовуємо нову мову до інтерфейсу
            }
        }

        private void rtbeditor_SelectionChanged(object sender, RoutedEventArgs e)
        {
            object temp = rtbeditor.Selection.GetPropertyValue(Inline.FontWeightProperty);
            btnBold.IsChecked = (temp != DependencyProperty.UnsetValue) && temp.Equals(FontWeights.Bold);

            temp = rtbeditor.Selection.GetPropertyValue(Inline.FontStyleProperty);
            btnItalic.IsChecked = (temp != DependencyProperty.UnsetValue) && temp.Equals(FontStyles.Italic);

            temp = rtbeditor.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
            btnUnderline.IsChecked = (temp != DependencyProperty.UnsetValue) && temp.Equals(TextDecorations.Underline);

            temp = rtbeditor.Selection.GetPropertyValue(Inline.FontFamilyProperty);
            if (temp != DependencyProperty.UnsetValue)
                cmbfontfamily.SelectedItem = temp;

            temp = rtbeditor.Selection.GetPropertyValue(Inline.FontSizeProperty);
            if (temp != DependencyProperty.UnsetValue)
                cmbfontsize.Text = temp.ToString();
        }

        private void Open_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*";

            if (dlg.ShowDialog() == true)
            {
                using (FileStream filestream = new FileStream(dlg.FileName, FileMode.Open))
                {
                    TextRange range = new TextRange(rtbeditor.Document.ContentStart, rtbeditor.Document.ContentEnd);
                    range.Load(filestream, DataFormats.Rtf);
                }
            }
        }

        private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*";

            if (dlg.ShowDialog() == true)
            {
                using (FileStream filestream = new FileStream(dlg.FileName, FileMode.Create))
                {
                    TextRange range = new TextRange(rtbeditor.Document.ContentStart, rtbeditor.Document.ContentEnd);
                    range.Save(filestream, DataFormats.Rtf);
                }
            }
        }

        private void cmbfontfamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbfontfamily.SelectedItem != null)
            {
                rtbeditor.Selection.ApplyPropertyValue(Inline.FontFamilyProperty, cmbfontfamily.SelectedItem);
            }
        }

        private void cmbfontsize_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(cmbfontsize.Text))
            {
                rtbeditor.Selection.ApplyPropertyValue(Inline.FontSizeProperty, cmbfontsize.Text);
            }
        }

        private void btnAlignLeft_Click(object sender, RoutedEventArgs e) // Обробник для вирівнювання тексту по лівому краю
        {
            rtbeditor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Left);
        }

        private void btnAlignCenter_Click(object sender, RoutedEventArgs e) // Обробник для вирівнювання тексту по центру
        {
            rtbeditor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Center);
        }

        private void btnAlignRight_Click(object sender, RoutedEventArgs e) // Обробник для вирівнювання тексту по правому краю
        {
            rtbeditor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Right);
        }

        private void btnInsertImage_Click(object sender, RoutedEventArgs e) // Обробник для вставки зображення
        {
            OpenFileDialog dlg = new OpenFileDialog();  // Створюємо діалогове вікно для вибору файлу зображення
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (dlg.ShowDialog() == true) // Якщо користувач вибрав файл зображення і підтвердив вибір
            {
                BitmapImage bitmap = new BitmapImage();// Створюємо BitmapImage для завантаження зображення 
                bitmap.BeginInit();  // Починаємо ініціалізацію BitmapImage
                bitmap.UriSource = new Uri(dlg.FileName, UriKind.Absolute); // Встановлюємо джерело зображення
                bitmap.CacheOption = BitmapCacheOption.OnLoad; // Встановлюємо опцію кешування, щоб зображення було доступне після закриття потока
                bitmap.EndInit(); // Завершуємо ініціалізацію BitmapImage

                System.Windows.Controls.Image img = new System.Windows.Controls.Image(); // Створюємо Image control для відображення зображення в RichTextBox
                img.Source = bitmap;  // Встановлюємо джерело зображення для Image control
                img.Width = 150; // Встановлюємо ширину зображення (можна змінити за потребою)
                img.Stretch = Stretch.Uniform;// Встановлюємо режим масштабування зображення, щоб зберегти пропорції

                InlineUIContainer container = new InlineUIContainer(img, rtbeditor.CaretPosition);// Створюємо InlineUIContainer для вставки Image control в RichTextBox на позиції каретки
                rtbeditor.CaretPosition = container.ElementEnd;// Переміщаємо каретку після вставленого зображення, щоб користувач міг продовжувати вводити текст після зображення
                rtbeditor.Focus(); // Встановлюємо фокус на RichTextBox, щоб користувач міг одразу продовжувати вводити текст після вставки зображення
            }
        }
    }
}