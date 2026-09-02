using System.Windows;
using System.Windows.Controls;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// LPDF UI Kit CheckBox control with theming support
    /// </summary>
    public class CheckBox : System.Windows.Controls.CheckBox
    {
        static CheckBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(CheckBox),
                new FrameworkPropertyMetadata(typeof(CheckBox)));
        }

        public CheckBox()
        {
            // Set default values
            this.MinHeight = 20;
            this.Padding = new Thickness(4, 0, 4, 0);
        }

        /// <summary>
        /// Identifies the Size dependency property.
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(nameof(Size), typeof(ControlSize), typeof(CheckBox),
                new PropertyMetadata(ControlSize.Medium));

        /// <summary>
        /// Gets or sets the checkbox size
        /// </summary>
        public ControlSize Size
        {
            get => (ControlSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }
    }
}