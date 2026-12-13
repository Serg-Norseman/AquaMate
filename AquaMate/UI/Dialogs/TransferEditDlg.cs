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
using AquaMate.Core.Model;

namespace AquaMate.UI.Dialogs
{
    public partial class TransferEditDlg : EditDialog, ITransferEditorView
    {
        private readonly TransferEditorPresenter fPresenter;

        public TransferEditDlg()
        {
            InitializeComponent();

            btnAccept.Image = UIHelper.LoadResourceImage("btn_accept.gif");
            btnCancel.Image = UIHelper.LoadResourceImage("btn_cancel.gif");

            fPresenter = new TransferEditorPresenter(this);
        }

        public override void SetLocale()
        {
            Text = Localizer.LS(LSID.Transfer);
            btnAccept.Text = Localizer.LS(LSID.Accept);
            btnCancel.Text = Localizer.LS(LSID.Cancel);

            lblName.Text = Localizer.LS(LSID.Item);
            lblSource.Text = Localizer.LS(LSID.SourceTank);
            lblTarget.Text = Localizer.LS(LSID.TargetTank);
            lblDate.Text = Localizer.LS(LSID.Date);
            lblType.Text = Localizer.LS(LSID.Type);
            lblCause.Text = Localizer.LS(LSID.Cause);
            lblQty.Text = Localizer.LS(LSID.Quantity);
            lblUnitPrice.Text = Localizer.LS(LSID.UnitPrice);
            lblShop.Text = Localizer.LS(LSID.Shop);
        }

        public void SetContext(IModel model, Transfer record)
        {
            fPresenter.SetContext(model, record);
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            DialogResult = fPresenter.ApplyChanges() ? DialogResult.OK : DialogResult.None;
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            fPresenter.ChangeSelectedType();
        }

        private void cmbAquarium_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back) {
                var comboBox = sender as ComboBox;
                if (comboBox != null) {
                    comboBox.SelectedItem = null;
                }
            }
        }

        #region View interface implementation

        TextBox ITransferEditorView.NameField
        {
            get { return txtName; }
        }

        ComboBox ITransferEditorView.SourceCombo
        {
            get { return cmbSource; }
        }

        ComboBox ITransferEditorView.TargetCombo
        {
            get { return cmbTarget; }
        }

        DateTimePicker ITransferEditorView.DateField
        {
            get { return dtpDate; }
        }

        ComboBox ITransferEditorView.TypeCombo
        {
            get { return cmbType; }
        }

        TextBox ITransferEditorView.CauseField
        {
            get { return txtCause; }
        }

        TextBox ITransferEditorView.QuantityField
        {
            get { return txtQty; }
        }

        TextBox ITransferEditorView.UnitPriceField
        {
            get { return txtUnitPrice; }
        }

        ComboBox ITransferEditorView.ShopCombo
        {
            get { return cmbShop; }
        }

        #endregion
    }
}
