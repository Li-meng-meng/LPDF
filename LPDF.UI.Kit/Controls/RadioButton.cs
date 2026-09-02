using System.Windows;
using System.Windows.Controls;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// LPDF UI Kit RadioButton control with theming support
    /// </summary>
    public class RadioButton : System.Windows.Controls.RadioButton
    {
        static RadioButton()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(RadioButton),
                new FrameworkPropertyMetadata(typeof(RadioButton)));
        }

        public RadioButton()
        {
            // Set default values
            this.MinHeight = 20;
            this.Padding = new Thickness(4, 0, 4, 0);
        }

        /// <summary>
        /// Identifies the Size dependency property.
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(nameof(Size), typeof(ControlSize), typeof(RadioButton),
                new PropertyMetadata(ControlSize.Medium));

        /// <summary>
        /// Gets or sets the radiobutton size
        /// </summary>
        public ControlSize Size
        {
            get => (ControlSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }
    }
}