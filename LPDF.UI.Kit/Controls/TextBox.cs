using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// LPDF UI Kit TextBox control with theming support
    /// </summary>
    public class TextBox : System.Windows.Controls.TextBox
    {
        static TextBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TextBox),
                new FrameworkPropertyMetadata(typeof(TextBox)));
        }

        public TextBox()
        {
            // Set default values
            this.Height = 32;
            this.Padding = new Thickness(8, 6, 8, 6);
            this.VerticalContentAlignment = VerticalAlignment.Center;
            this.BorderThickness = new Thickness(1, 1, 1, 1);
        }

        /// <summary>
        /// Identifies the Watermark dependency property.
        /// </summary>
        public static readonly DependencyProperty WatermarkProperty =
            DependencyProperty.Register(nameof(Watermark), typeof(string), typeof(TextBox),
                new PropertyMetadata(string.Empty));

        /// <summary>
        /// Gets or sets the watermark text displayed when the textbox is empty
        /// </summary>
        public string Watermark
        {
            get => (string)GetValue(WatermarkProperty);
            set => SetValue(WatermarkProperty, value);
        }

        /// <summary>
        /// Identifies the Size dependency property.
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(nameof(Size), typeof(ControlSize), typeof(TextBox),
                new PropertyMetadata(ControlSize.Medium, OnSizeChanged));

        /// <summary>
        /// Gets or sets the textbox size
        /// </summary>
        public ControlSize Size
        {
            get => (ControlSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        /// <summary>
        /// Identifies the HasText dependency property.
        /// </summary>
        public static readonly DependencyProperty HasTextProperty =
            DependencyProperty.Register(nameof(HasText), typeof(bool), typeof(TextBox),
                new PropertyMetadata(false));

        /// <summary>
        /// Gets whether the textbox has text content
        /// </summary>
        public bool HasText
        {
            get => (bool)GetValue(HasTextProperty);
            private set => SetValue(HasTextProperty, value);
        }

        private static void OnSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                textBox.UpdateSize();
            }
        }

        private void UpdateSize()
        {
            switch (Size)
            {
                case ControlSize.Small:
                    this.Height = 24;
                    this.Padding = new Thickness(6, 4, 6, 4);
                    break;
                case ControlSize.Medium:
                    this.Height = 32;
                    this.Padding = new Thickness(8, 6, 8, 6);
                    break;
                case ControlSize.Large:
                    this.Height = 40;
                    this.Padding = new Thickness(12, 8, 12, 8);
                    break;
            }
        }

        protected override void OnTextChanged(TextChangedEventArgs e)
        {
            base.OnTextChanged(e);
            HasText = !string.IsNullOrEmpty(this.Text);
        }
    }
}