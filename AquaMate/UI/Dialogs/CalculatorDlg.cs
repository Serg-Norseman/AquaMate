/*
 *  AquaMate, home aquariums manager.
 *  Copyright (C) 2019-2026 by Sergey V. Zhdanovskih.
 *  
 *  Licensed under the GNU General Public License (GPL) v3.
 *  See LICENSE file in the project root for full license information.
 */

using System;
using System.Windows.Forms;
using AquaMate.Core;

namespace AquaMate.UI.Dialogs
{
    public partial class CalculatorDlg : EditDialog, ICalculatorView
    {
        private readonly CalculatorPresenter fPresenter;

        public CalculatorDlg()
        {
            InitializeComponent();

            fPresenter = new CalculatorPresenter(this);
        }

        public override void SetLocale()
        {
            Text = Localizer.LS(LSID.Calculator);
            btnCalc.Text = Localizer.LS(LSID.Calculate);
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (fPresenter != null) {
                fPresenter.ChangeSelectedType();
            }
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            fPresenter.Calculate();
        }

        private void CalculatorDlg_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
        }

        #region View interface implementation

        ComboBox ICalculatorView.TypeCombo
        {
            get { return cmbType; }
        }

        PropertyGrid ICalculatorView.ArgsGrid
        {
            get { return pgArgs; }
        }

        TextBox ICalculatorView.DescriptionField
        {
            get { return txtDescription; }
        }

        #endregion
    }
}
