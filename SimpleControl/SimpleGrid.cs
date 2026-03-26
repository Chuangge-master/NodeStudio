using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SimpleControl
{
    public class SimpleGrid : Grid
    {
        #region Columns 依赖属性
        public static readonly DependencyProperty ColumnsProperty =
            DependencyProperty.Register(
                "Columns",
                typeof(string),
                typeof(SimpleGrid),
                new PropertyMetadata(string.Empty, OnColumnsChanged));

        public string Columns
        {
            get => (string)GetValue(ColumnsProperty);
            set => SetValue(ColumnsProperty, value);
        }

        private static void OnColumnsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SimpleGrid grid)
            {
                grid.UpdateColumnDefinitions();
            }
        }
        #endregion

        #region Rows 依赖属性
        public static readonly DependencyProperty RowsProperty =
            DependencyProperty.Register(
                "Rows",
                typeof(string),
                typeof(SimpleGrid),
                new PropertyMetadata(string.Empty, OnRowsChanged));

        public string Rows
        {
            get => (string)GetValue(RowsProperty);
            set => SetValue(RowsProperty, value);
        }

        private static void OnRowsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SimpleGrid grid)
            {
                grid.UpdateRowDefinitions();
            }
        }
        #endregion

        private void UpdateColumnDefinitions()
        {
            ColumnDefinitions.Clear();

            if (string.IsNullOrWhiteSpace(Columns))
                return;

            var parts = Columns.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                var width = ParseGridLength(part.Trim());
                ColumnDefinitions.Add(new ColumnDefinition { Width = width });
            }
        }

        private void UpdateRowDefinitions()
        {
            RowDefinitions.Clear();

            if (string.IsNullOrWhiteSpace(Rows))
                return;

            var parts = Rows.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                var height = ParseGridLength(part.Trim());
                RowDefinitions.Add(new RowDefinition { Height = height });
            }
        }
        private GridLength ParseGridLength(string value)
        {
            value = value.Trim();

            if (string.Equals(value, "Auto", StringComparison.OrdinalIgnoreCase))
                return GridLength.Auto;

            if (value.EndsWith("*"))
            {
                var starValue = value.TrimEnd('*');
                if (string.IsNullOrEmpty(starValue))
                    return new GridLength(1, GridUnitType.Star);

                if (double.TryParse(starValue, out var d))
                    return new GridLength(d, GridUnitType.Star);
            }

            if (double.TryParse(value, out var pixel))
                return new GridLength(pixel, GridUnitType.Pixel);

            return GridLength.Auto;
        }
    }
}
