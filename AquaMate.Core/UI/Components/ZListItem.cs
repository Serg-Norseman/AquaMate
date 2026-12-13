/*
 *  AquaMate, home aquariums manager.
 *  Copyright (C) 2019-2026 by Sergey V. Zhdanovskih.
 *
 *  Licensed under the GNU General Public License (GPL) v3.
 *  See LICENSE file in the project root for full license information.
 */

using System;
using System.Windows.Forms;

namespace AquaMate.UI.Components
{
    /// <summary>
    ///   ListViewItem with ordinal text comparison, used for sorting
    ///   the first column of <see cref="ZListView"/>.
    /// </summary>
    public class ZListItem : ListViewItem, IComparable
    {
        public ZListItem()
        {
        }

        public int CompareTo(object obj)
        {
            ZListItem otherItem = obj as ZListItem;
            return (otherItem == null) ? -1 : string.Compare(this.Text, otherItem.Text, false);
        }
    }
}
