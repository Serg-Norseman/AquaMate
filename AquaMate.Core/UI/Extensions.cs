/*
 *  AquaMate, home aquariums manager.
 *  Copyright (C) 2019-2026 by Sergey V. Zhdanovskih.
 *
 *  Licensed under the GNU General Public License (GPL) v3.
 *  See LICENSE file in the project root for full license information.
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AquaMate.Core;
using BSLib;

namespace AquaMate.UI
{
    /// <summary>
    ///
    /// </summary>
    public static class Extensions
    {
        public static double GetDecimalVal(this TextBox textBox, double defaultValue = 0.0d)
        {
            string strVal = textBox.Text;
            return ConvertHelper.ParseFloat(strVal, defaultValue, true);
        }

        public static void SetDecimalVal(this TextBox textBox, double value, int decimalDigits = 2, bool hideZero = false)
        {
            if (double.IsNaN(value) || (value == 0.0d && hideZero)) {
                textBox.Text = string.Empty;
                return;
            }

            string fmt = "0.".PadRight(2 + decimalDigits, '0');
            string strVal = value.ToString(fmt, ALCore.SQLITE_NFI);
            textBox.Text = strVal;
        }


        public static DateTime GetCheckedDate(this DateTimePicker dateTimeBox)
        {
            return dateTimeBox.Checked ? dateTimeBox.Value : new DateTime(0);
        }

        public static void SetCheckedDate(this DateTimePicker dateTimeBox, DateTime value)
        {
            dateTimeBox.Checked = !ALCore.IsZeroDate(value);
            if (dateTimeBox.Checked) {
                dateTimeBox.Value = value;
            }
        }


        public static void AddItem<T>(this ComboBox comboBox, string text, T tag)
        {
            comboBox.Items.Add(new ComboItem<T>(text, tag));
        }

        public static void Add(this ComboBox comboBox, object item)
        {
            comboBox.Items.Add(item);
        }

        public static void AddRange(this ComboBox comboBox, IEnumerable<object> items, bool sorted = false)
        {
            comboBox.Items.Clear();
            comboBox.Sorted = false;
            foreach (object item in items) {
                comboBox.Items.Add(item);
            }
            comboBox.Sorted = sorted;
        }

        public static void Clear(this ComboBox comboBox)
        {
            comboBox.Items.Clear();
        }

        public static T GetSelectedTag<T>(this ComboBox comboBox)
        {
            object selectedItem = comboBox.SelectedItem;
            ComboItem<T> comboItem = selectedItem as ComboItem<T>;
            T itemTag = (comboItem != null) ? comboItem.Tag : default(T);
            return itemTag;
        }

        public static void SetSelectedTag<T>(this ComboBox comboBox, T tagValue, bool allowDefault = true)
        {
            foreach (object item in comboBox.Items) {
                ComboItem<T> comboItem = item as ComboItem<T>;

                if (comboItem != null && object.Equals(comboItem.Tag, tagValue)) {
                    comboBox.SelectedItem = item;
                    return;
                }
            }

            if (allowDefault) {
                comboBox.SelectedIndex = 0;
            }
        }


        public static void SetForeColor(this ListViewItem listItem, int color)
        {
            if (listItem == null) return;

            int red = (color >> 16) & 0xFF;
            int green = (color >> 8) & 0xFF;
            int blue = (color >> 0) & 0xFF;
            listItem.ForeColor = Color.FromArgb(red, green, blue);
        }

        public static void SetBackColor(this ListViewItem listItem, int color)
        {
            if (listItem == null) return;

            int red = (color >> 16) & 0xFF;
            int green = (color >> 8) & 0xFF;
            int blue = (color >> 0) & 0xFF;
            listItem.BackColor = Color.FromArgb(red, green, blue);
        }
    }
}
