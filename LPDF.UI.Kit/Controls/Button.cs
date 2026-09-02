using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// LPDF UI Kit Button control with theming support
    /// </summary>
    public class Button : System.Windows.Controls.Button
    {
        static Button()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(Button),
                new FrameworkPropertyMetadata(typeof(Button)));
        }

        public Button()
        {
            // Set default size
            this.Height = 32;
            this.MinWidth = 80;
            this.Padding = new Thickness(12, 8, 12, 8);
        }

        /// <summary>
        /// Identifies the ButtonType dependency property.
        /// </summary>
        public static readonly DependencyProperty ButtonTypeProperty =
            DependencyProperty.Register(nameof(ButtonType), typeof(ButtonType), typeof(Button),
                new PropertyMetadata(ButtonType.Primary));

        /// <summary>
        /// Gets or sets the button type/style
        /// </summary>
        public ButtonType ButtonType
        {
            get => (ButtonType)GetValue(ButtonTypeProperty);
            set => SetValue(ButtonTypeProperty, value);
        }

        /// <summary>
        /// Identifies the Size dependency property.
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(nameof(Size), typeof(ControlSize), typeof(Button),
                new PropertyMetadata(ControlSize.Medium, OnSizeChanged));

        /// <summary>
        /// Gets or sets the button size
        /// </summary>
        public ControlSize Size
        {
            get => (ControlSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        private static void OnSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Button button)
            {
                button.UpdateSize();
            }
        }

        private void UpdateSize()
        {
            switch (Size)
            {
                case ControlSize.Small:
                    this.Height = 24;
                    this.Padding = new Thickness(8, 4, 8, 4);
                    break;
                case ControlSize.Medium:
                    this.Height = 32;
                    this.Padding = new Thickness(12, 8, 12, 8);
                    break;
                case ControlSize.Large:
                    this.Height = 40;
                    this.Padding = new Thickness(16, 10, 16, 10);
                    break;
            }
        }
    }

    /// <summary>
    /// Button style types
    /// </summary>
    public enum ButtonType
    {
        Primary,
        Secondary,
        Accent,
        Success,
        Warning,
        Error,
        Text,
        Icon
    }

    /// <summary>
    /// Control size variants
    /// </summary>
    public enum ControlSize
    {
        Small,
        Medium,
        Large
    }
}