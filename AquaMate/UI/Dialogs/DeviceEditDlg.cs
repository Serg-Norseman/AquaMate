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
    public partial class DeviceEditDlg : EditDialog, IDeviceEditorView
    {
        private readonly DeviceEditorPresenter fPresenter;

        public DeviceEditDlg()
        {
            InitializeComponent();

            btnAccept.Image = UIHelper.LoadResourceImage("btn_accept.gif");
            btnCancel.Image = UIHelper.LoadResourceImage("btn_cancel.gif");

            fPresenter = new DeviceEditorPresenter(this);
        }

        public override void SetLocale()
        {
            Text = Localizer.LS(LSID.Device);
            btnAccept.Text = Localizer.LS(LSID.Accept);
            btnCancel.Text = Localizer.LS(LSID.Cancel);

            lblAquarium.Text = Localizer.LS(LSID.Aquarium);
            lblName.Text = Localizer.LS(LSID.Name);
            lblBrand.Text = Localizer.LS(LSID.Brand);
            chkEnabled.Text = Localizer.LS(LSID.Enabled);
            chkDigital.Text = Localizer.LS(LSID.Digital);
            lblType.Text = Localizer.LS(LSID.Type);
            lblPower.Text = Localizer.LS(LSID.Power);
            lblWorkTime.Text = Localizer.LS(LSID.WorkTime);
            lblNote.Text = Localizer.LS(LSID.Note);
            lblTSDBPoint.Text = Localizer.LS(LSID.TSDBPoint);
            lblState.Text = Localizer.LS(LSID.State);
        }

        public void SetContext(IModel model, Device record)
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

        #region View interface implementation

        ComboBox IDeviceEditorView.AquariumCombo
        {
            get { return cmbAquarium; }
        }

        ComboBox IDeviceEditorView.TSPointsCombo
        {
            get { return cmbTSDBPoint; }
        }

        TextBox IDeviceEditorView.NameField
        {
            get { return txtName; }
        }

        ComboBox IDeviceEditorView.BrandCombo
        {
            get { return cmbBrand; }
        }

        CheckBox IDeviceEditorView.EnabledCheck
        {
            get { return chkEnabled; }
        }

        CheckBox IDeviceEditorView.DigitalCheck
        {
            get { return chkDigital; }
        }

        ComboBox IDeviceEditorView.TypeCombo
        {
            get { return cmbType; }
        }

        TextBox IDeviceEditorView.PowerField
        {
            get { return txtPower; }
        }

        TextBox IDeviceEditorView.WorkTimeField
        {
            get { return txtWorkTime; }
        }

        TextBox IDeviceEditorView.NoteField
        {
            get { return txtNote; }
        }

        ComboBox IDeviceEditorView.StateCombo
        {
            get { return cmbState; }
        }

        PropertyGrid IDeviceEditorView.PropsGrid
        {
            get { return pgProps; }
        }

        #endregion
    }
}
