/*
 *  AquaMate, home aquariums manager.
 *  Copyright (C) 2019-2026 by Sergey V. Zhdanovskih.
 *
 *  Licensed under the GNU General Public License (GPL) v3.
 *  See LICENSE file in the project root for full license information.
 */

namespace AquaMate.Core
{
    /// <summary>
    ///   An item of a combo box: display text paired with a typed tag value.
    /// </summary>
    public class ComboItem<T>
    {
        public string Text { get; private set; }

        public T Tag { get; private set; }

        public ComboItem(string text)
        {
            Text = text;
        }

        public ComboItem(string text, T tag)
        {
            Text = text;
            Tag = tag;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}
