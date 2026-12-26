using Samples.Common;
using System.Windows;
using System.Windows.Controls;

namespace Tester.UI
{
    public partial class ModelControl : UserControl
    {
        private readonly TestDocument m_Doc;

        public ModelControl(TestDocument doc)
        {
            InitializeComponent();

            m_Doc = doc;
            m_Doc.Selections.Changed += RefreshObjects;

            RefreshObjects();
        }

        private void RefreshObjects() => ctrlObjects.ItemsSource = m_Doc.Objects;

        private void OnObjectClick(object sender, RoutedEventArgs e)
            => m_Doc.Selections.Pick((TestSelObject)((Button)sender).DataContext);

        private void OnClearClick(object sender, RoutedEventArgs e) => m_Doc.Selections.Clear();
    }
}
