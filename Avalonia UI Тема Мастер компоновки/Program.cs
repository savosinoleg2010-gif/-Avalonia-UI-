using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Input;
using Avalonia.Themes.Fluent;
using Avalonia.Media.Imaging;
using System;
using System.IO;

namespace Avalonia_UI_Тема_Мастер_компоновки;

public class EmployeeCardWindow : Window
{
    private TextBlock? _positionValue;
    private TextBlock? _departmentValue;
    private TextBlock? _emailValue;
    private TextBlock? _phoneValue;
    private Button? _editButton;
    private Button? _saveButton;
    private bool _isEditMode;

    public EmployeeCardWindow()
    {
        Title = "Сотрудник: Савосин Олег";
        Width = 600;
        Height = 420;
        CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromRgb(242, 246, 252), 0),
                new GradientStop(Color.FromRgb(230, 235, 245), 1)
            }
        };
        
        // Корневой Grid
        var rootGrid = new Grid();
        
        // Определение столбцов
        rootGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(180)));
        rootGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
        
        // Определение строк
        rootGrid.RowDefinitions.Add(new RowDefinition(new GridLength(70)));
        rootGrid.RowDefinitions.Add(new RowDefinition(new GridLength(1, GridUnitType.Star)));
        rootGrid.RowDefinitions.Add(new RowDefinition(new GridLength(60)));
        
        Content = rootGrid;
        
        // ===== ЛЕВАЯ ПАНЕЛЬ С ФОТО =====
        var photoPanel = new Border
        {
            Margin = new Thickness(20, 20, 12, 20),
            CornerRadius = new CornerRadius(16),
            BoxShadow = new BoxShadows(new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 8,
                Blur = 25,
                Spread = 0,
                Color = Color.FromArgb(50, 66, 133, 244)
            })
        };
        Grid.SetColumn(photoPanel, 0);
        Grid.SetRow(photoPanel, 0);
        Grid.SetRowSpan(photoPanel, 2);
        
        // Градиентный фон для фото
        var photoGradient = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromRgb(66, 133, 244), 0),
                new GradientStop(Color.FromRgb(100, 149, 237), 0.5),
                new GradientStop(Color.FromRgb(52, 101, 164), 1)
            }
        };
        photoPanel.Background = photoGradient;
        
        // Внутренняя рамка для фото
        var photoInner = new Border
        {
            Background = Brushes.White,
            Margin = new Thickness(4),
            CornerRadius = new CornerRadius(12)
        };
        
        // Изображение сотрудника
        var photoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "employee.jpg");
        System.Diagnostics.Debug.WriteLine($"Путь к фото: {photoPath}");
        System.Diagnostics.Debug.WriteLine($"Файл существует: {File.Exists(photoPath)}");
        
        if (File.Exists(photoPath))
        {
            try
            {
                using var stream = File.OpenRead(photoPath);
                var bitmap = new Bitmap(stream);
                var imageControl = new Image
                {
                    Source = bitmap,
                    Stretch = Stretch.UniformToFill,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                photoInner.Child = imageControl;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки фото: {ex.Message}");
                photoInner.Child = CreatePhotoPlaceholder();
            }
        }
        else
        {
            photoInner.Child = CreatePhotoPlaceholder();
        }
        
        photoPanel.Child = photoInner;
        rootGrid.Children.Add(photoPanel);
        
        // ===== ВЕРХНЯЯ ПАНЕЛЬ С ИМЕНЕМ =====
        var headerBorder = new Border
        {
            Margin = new Thickness(15, 18, 20, 10),
            CornerRadius = new CornerRadius(12),
            BoxShadow = new BoxShadows(new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 4,
                Blur = 15,
                Color = Color.FromArgb(60, 66, 133, 244)
            })
        };
        Grid.SetColumn(headerBorder, 1);
        Grid.SetRow(headerBorder, 0);
        
        var headerGradient = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromRgb(66, 133, 244), 0),
                new GradientStop(Color.FromRgb(100, 149, 237), 0.5),
                new GradientStop(Color.FromRgb(52, 101, 164), 1)
            }
        };
        headerBorder.Background = headerGradient;
        
        var headerPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(20, 12, 20, 12)
        };
        
        var nameLabel = new TextBlock
        {
            Text = "КАРТОЧКА СОТРУДНИКА",
            FontSize = 10,
            FontWeight = FontWeight.ExtraBold,
            Foreground = new SolidColorBrush(Color.FromArgb(160, 255, 255, 255)),
            LetterSpacing = 2
        };
        
        var nameValue = new TextBlock
        {
            Text = "Савосин Олег Александрович",
            FontSize = 20,
            FontWeight = FontWeight.Bold,
            Foreground = Brushes.White,
            Margin = new Thickness(0, 4, 0, 0),
            TextWrapping = TextWrapping.Wrap
        };
        
        headerPanel.Children.Add(nameLabel);
        headerPanel.Children.Add(nameValue);
        headerBorder.Child = headerPanel;
        rootGrid.Children.Add(headerBorder);
        
        // ===== ДАННЫЕ АНКЕТЫ =====
        var dataBorder = new Border
        {
            Margin = new Thickness(15, 12, 20, 15),
            CornerRadius = new CornerRadius(14),
            Background = Brushes.White,
            BoxShadow = new BoxShadows(new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 5,
                Blur = 20,
                Color = Color.FromArgb(40, 0, 0, 0)
            })
        };
        Grid.SetColumn(dataBorder, 1);
        Grid.SetRow(dataBorder, 1);
        
        var dataGrid = new Grid();
        dataGrid.Margin = new Thickness(20);
        dataGrid.RowDefinitions.Add(new RowDefinition());
        dataGrid.RowDefinitions.Add(new RowDefinition());
        dataGrid.RowDefinitions.Add(new RowDefinition());
        dataGrid.RowDefinitions.Add(new RowDefinition());
        dataGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(95)));
        dataGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
        
        // Разделители
        for (int i = 0; i < 3; i++)
        {
            var separator = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(235, 240, 245)),
                Height = 1,
                Margin = new Thickness(0, 0, 0, 0)
            };
            Grid.SetRow(separator, i + 1);
            Grid.SetColumn(separator, 0);
            Grid.SetColumnSpan(separator, 2);
            separator.VerticalAlignment = VerticalAlignment.Top;
            separator.Margin = new Thickness(0, i == 0 ? 42 : 42, 0, 0);
            dataGrid.Children.Add(separator);
        }
        
        // Должность
        var positionLabel = new TextBlock
        {
            Text = "Должность",
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(140, 150, 165)),
            FontSize = 11,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(positionLabel, 0);
        Grid.SetColumn(positionLabel, 0);
        
        _positionValue = new TextBlock
        {
            Text = "Старший разработчик",
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(45, 55, 75)),
            FontSize = 15,
            FontWeight = FontWeight.Medium,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(_positionValue, 0);
        Grid.SetColumn(_positionValue, 1);
        
        // Отдел
        var departmentLabel = new TextBlock
        {
            Text = "Отдел",
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(140, 150, 165)),
            FontSize = 11,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(departmentLabel, 1);
        Grid.SetColumn(departmentLabel, 0);
        
        _departmentValue = new TextBlock
        {
            Text = "IT-разработки",
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(45, 55, 75)),
            FontSize = 15,
            FontWeight = FontWeight.Medium,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(_departmentValue, 1);
        Grid.SetColumn(_departmentValue, 1);
        
        // Email
        var emailLabel = new TextBlock
        {
            Text = "Email",
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(140, 150, 165)),
            FontSize = 11,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(emailLabel, 2);
        Grid.SetColumn(emailLabel, 0);
        
        _emailValue = new TextBlock
        {
            Text = "savosin@company.com",
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(45, 55, 75)),
            FontSize = 15,
            FontWeight = FontWeight.Medium,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(_emailValue, 2);
        Grid.SetColumn(_emailValue, 1);
        
        // Телефон
        var phoneLabel = new TextBlock
        {
            Text = "Телефон",
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(140, 150, 165)),
            FontSize = 11,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(phoneLabel, 3);
        Grid.SetColumn(phoneLabel, 0);
        
        _phoneValue = new TextBlock
        {
            Text = "+7 (999) 123-45-67",
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(45, 55, 75)),
            FontSize = 15,
            FontWeight = FontWeight.Medium,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(_phoneValue, 3);
        Grid.SetColumn(_phoneValue, 1);
        
        dataGrid.Children.Add(positionLabel);
        dataGrid.Children.Add(_positionValue);
        dataGrid.Children.Add(departmentLabel);
        dataGrid.Children.Add(_departmentValue);
        dataGrid.Children.Add(emailLabel);
        dataGrid.Children.Add(_emailValue);
        dataGrid.Children.Add(phoneLabel);
        dataGrid.Children.Add(_phoneValue);
        
        dataBorder.Child = dataGrid;
        rootGrid.Children.Add(dataBorder);
        
        // ===== КНОПКИ УПРАВЛЕНИЯ =====
        var buttonsBorder = new Border
        {
            Margin = new Thickness(15, 10, 20, 18),
            CornerRadius = new CornerRadius(12),
            Background = new SolidColorBrush(Color.FromRgb(250, 251, 253))
        };
        Grid.SetColumn(buttonsBorder, 0);
        Grid.SetColumnSpan(buttonsBorder, 2);
        Grid.SetRow(buttonsBorder, 2);
        
        var buttonsPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(15, 0, 15, 0),
            Spacing = 12
        };
        
        // Кнопка "Редактировать"
        _editButton = new Button
        {
            Content = "✎ Редактировать",
            Width = 130,
            Height = 40,
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.FromRgb(255, 193, 7), 0),
                    new GradientStop(Color.FromRgb(255, 173, 51), 1)
                }
            },
            Foreground = new SolidColorBrush(Color.FromRgb(100, 80, 0)),
            FontWeight = FontWeight.SemiBold,
            FontSize = 13,
            CornerRadius = new CornerRadius(8),
            Cursor = new Cursor(StandardCursorType.Hand),
            BorderThickness = new Thickness(0),
            Padding = new Thickness(15, 0, 15, 0)
        };
        _editButton.Click += EditButton_Click;
        
        // Кнопка "Сохранить"
        _saveButton = new Button
        {
            Content = "✓ Сохранить",
            Width = 130,
            Height = 40,
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.FromRgb(76, 175, 80), 0),
                    new GradientStop(Color.FromRgb(56, 142, 60), 1)
                }
            },
            Foreground = Brushes.White,
            FontWeight = FontWeight.SemiBold,
            FontSize = 13,
            CornerRadius = new CornerRadius(8),
            Cursor = new Cursor(StandardCursorType.Hand),
            BorderThickness = new Thickness(0),
            IsEnabled = false,
            Padding = new Thickness(15, 0, 15, 0)
        };
        _saveButton.Click += SaveButton_Click;
        
        // Кнопка "Отмена"
        var cancelButton = new Button
        {
            Content = "✕ Отмена",
            Width = 120,
            Height = 40,
            Background = new SolidColorBrush(Color.FromRgb(235, 240, 245)),
            Foreground = new SolidColorBrush(Color.FromRgb(80, 90, 105)),
            FontWeight = FontWeight.SemiBold,
            FontSize = 13,
            CornerRadius = new CornerRadius(8),
            Cursor = new Cursor(StandardCursorType.Hand),
            BorderThickness = new Thickness(0),
            Padding = new Thickness(15, 0, 15, 0)
        };
        cancelButton.Click += CancelButton_Click;
        
        buttonsPanel.Children.Add(_editButton);
        buttonsPanel.Children.Add(_saveButton);
        buttonsPanel.Children.Add(cancelButton);
        
        buttonsBorder.Child = buttonsPanel;
        rootGrid.Children.Add(buttonsBorder);
    }
    
    private Grid CreatePhotoPlaceholder()
    {
        var placeholder = new Grid();
        
        var headCircle = new Border
        {
            Width = 55,
            Height = 55,
            CornerRadius = new CornerRadius(27.5),
            Background = new SolidColorBrush(Color.FromRgb(100, 149, 237)),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, -15, 0, 0)
        };
        
        var bodyCircle = new Border
        {
            Width = 75,
            Height = 40,
            CornerRadius = new CornerRadius(37.5, 37.5, 0, 0),
            Background = new SolidColorBrush(Color.FromRgb(100, 149, 237)),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, 15)
        };
        
        placeholder.Children.Add(headCircle);
        placeholder.Children.Add(bodyCircle);
        
        return placeholder;
    }
    
    private void EditButton_Click(object? sender, RoutedEventArgs e)
    {
        _isEditMode = true;
        
        // Включаем редактирование
        _positionValue!.Classes.Add("editable");
        _departmentValue!.Classes.Add("editable");
        _emailValue!.Classes.Add("editable");
        _phoneValue!.Classes.Add("editable");
        
        // Создаём TextBox для редактирования
        MakeEditable(_positionValue, ref _positionValue);
        MakeEditable(_departmentValue, ref _departmentValue);
        MakeEditable(_emailValue, ref _emailValue);
        MakeEditable(_phoneValue, ref _phoneValue);
        
        // Обновляем состояние кнопок
        _editButton!.IsEnabled = false;
        _editButton.Background = new SolidColorBrush(Color.FromRgb(220, 220, 220));
        _editButton.Foreground = new SolidColorBrush(Color.FromRgb(150, 150, 150));
        
        _saveButton!.IsEnabled = true;
    }
    
    private void MakeEditable(TextBlock textBlock, ref TextBlock reference)
    {
        var parent = textBlock.Parent as Grid;
        if (parent == null) return;
        
        var row = Grid.GetRow(textBlock);
        var column = Grid.GetColumn(textBlock);
        var margin = textBlock.Margin;
        var verticalAlignment = textBlock.VerticalAlignment;
        
        var textBox = new TextBox
        {
            Text = textBlock.Text,
            FontSize = textBlock.FontSize,
            FontWeight = textBlock.FontWeight,
            Margin = margin,
            VerticalAlignment = verticalAlignment,
            CornerRadius = new CornerRadius(6),
            BorderBrush = new SolidColorBrush(Color.FromRgb(66, 133, 244)),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(8, 4, 8, 4),
            Background = Brushes.White,
            Watermark = "Введите значение..."
        };
        
        Grid.SetRow(textBox, row);
        Grid.SetColumn(textBox, column);
        
        parent.Children.Remove(textBlock);
        parent.Children.Add(textBox);
        
        // Сохраняем ссылку на TextBox в reference (через Tag)
        textBlock.Tag = textBox;
    }
    
    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        _isEditMode = false;
        
        // Проходим по всем элементам и сохраняем данные
        SaveEditable(_positionValue);
        SaveEditable(_departmentValue);
        SaveEditable(_emailValue);
        SaveEditable(_phoneValue);
        
        // Обновляем состояние кнопок
        _editButton!.IsEnabled = true;
        _editButton.Background = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromRgb(255, 193, 7), 0),
                new GradientStop(Color.FromRgb(255, 173, 51), 1)
            }
        };
        _editButton.Foreground = new SolidColorBrush(Color.FromRgb(100, 80, 0));
        
        _saveButton!.IsEnabled = false;
        
        // Показываем уведомление
        ShowNotification("Данные успешно сохранены!");
    }
    
    private void SaveEditable(TextBlock? textBlock)
    {
        if (textBlock == null || textBlock.Tag is not TextBox textBox) return;
        
        var parent = textBox.Parent as Grid;
        if (parent == null) return;
        
        textBlock.Text = textBox.Text ?? string.Empty;
        
        parent.Children.Remove(textBox);
        parent.Children.Add(textBlock);
        
        Grid.SetRow(textBlock, Grid.GetRow(textBox));
        Grid.SetColumn(textBlock, Grid.GetColumn(textBox));
        textBlock.Margin = textBox.Margin;
        textBlock.VerticalAlignment = textBox.VerticalAlignment;
        
        textBlock.Tag = null;
    }
    
    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_isEditMode)
        {
            // Отменяем редактирование
            CancelEditable(_positionValue);
            CancelEditable(_departmentValue);
            CancelEditable(_emailValue);
            CancelEditable(_phoneValue);
            
            _editButton!.IsEnabled = true;
            _editButton.Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.FromRgb(255, 193, 7), 0),
                    new GradientStop(Color.FromRgb(255, 173, 51), 1)
                }
            };
            _editButton.Foreground = new SolidColorBrush(Color.FromRgb(100, 80, 0));
            
            _saveButton!.IsEnabled = false;
            _isEditMode = false;
        }
        else
        {
            Close();
        }
    }
    
    private void CancelEditable(TextBlock? textBlock)
    {
        if (textBlock == null || textBlock.Tag is not TextBox textBox) return;
        
        var parent = textBox.Parent as Grid;
        if (parent == null) return;
        
        parent.Children.Remove(textBox);
        parent.Children.Add(textBlock);
        
        Grid.SetRow(textBlock, Grid.GetRow(textBox));
        Grid.SetColumn(textBlock, Grid.GetColumn(textBox));
        textBlock.Margin = textBox.Margin;
        textBlock.VerticalAlignment = textBox.VerticalAlignment;
        
        textBlock.Tag = null;
    }
    
    private void ShowNotification(string message)
    {
        var notificationWindow = new Window
        {
            Title = "Уведомление",
            Width = 300,
            Height = 120,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            SystemDecorations = SystemDecorations.BorderOnly,
            Background = Brushes.White
        };
        
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(new GridLength(1, GridUnitType.Star)));
        grid.RowDefinitions.Add(new RowDefinition(new GridLength(50)));
        
        var textBlock = new TextBlock
        {
            Text = message,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 14,
            Foreground = new SolidColorBrush(Color.FromRgb(45, 55, 75)),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(20)
        };
        
        var okButton = new Button
        {
            Content = "OK",
            Width = 80,
            Height = 35,
            HorizontalAlignment = HorizontalAlignment.Center,
            Background = new SolidColorBrush(Color.FromRgb(66, 133, 244)),
            Foreground = Brushes.White,
            FontWeight = FontWeight.SemiBold,
            CornerRadius = new CornerRadius(6),
            Cursor = new Cursor(StandardCursorType.Hand)
        };
        okButton.Click += (s, e) => notificationWindow.Close();
        
        grid.Children.Add(textBlock);
        Grid.SetRow(textBlock, 0);
        
        grid.Children.Add(okButton);
        Grid.SetRow(okButton, 1);
        
        notificationWindow.Content = grid;
        notificationWindow.ShowDialog(this);
    }
}

public class App : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        RequestedThemeVariant = ThemeVariant.Light;
    }
    
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new EmployeeCardWindow();
        }
        
        base.OnFrameworkInitializationCompleted();
    }
}

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var app = BuildAvaloniaApp();
        app.StartWithClassicDesktopLifetime(args);
    }
    
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
