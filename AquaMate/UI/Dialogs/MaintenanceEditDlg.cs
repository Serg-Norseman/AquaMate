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
    public partial class MaintenanceEditDlg : EditDialog, IMaintenanceEditorView
    {
        private readonly MaintenanceEditorPresenter fPresenter;

        public MaintenanceEditDlg()
        {
            InitializeComponent();

            btnAccept.Image = UIHelper.LoadResourceImage("btn_accept.gif");
            btnCancel.Image = UIHelper.LoadResourceImage("btn_cancel.gif");

            fPresenter = new MaintenanceEditorPresenter(this);
        }

        public override void SetLocale()
        {
            Text = Localizer.LS(LSID.Maintenance);
            btnAccept.Text = Localizer.LS(LSID.Accept);
            btnCancel.Text = Localizer.LS(LSID.Cancel);

            lblAquarium.Text = Localizer.LS(LSID.Aquarium);
            lblDateTime.Text = Localizer.LS(LSID.Date);
            lblType.Text = Localizer.LS(LSID.Type);
            lblValue.Text = Localizer.LS(LSID.Value);
            lblNote.Text = Localizer.LS(LSID.Note);
        }

        public void SetContext(IModel model, Maintenance record)
        {
            fPresenter.SetContext(model, record);
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            DialogResult = fPresenter.ApplyChanges() ? DialogResult.OK : DialogResult.None;
        }

        #region View interface implementation

        ComboBox IMaintenanceEditorView.AquariumCombo
        {
            get { return cmbAquarium; }
        }

        DateTimePicker IMaintenanceEditorView.TimestampField
        {
            get { return dtpDateTime; }
        }

        ComboBox IMaintenanceEditorView.TypeCombo
        {
            get { return cmbType; }
        }

        TextBox IMaintenanceEditorView.ValueField
        {
            get { return txtValue; }
        }

        TextBox IMaintenanceEditorView.NoteField
        {
            get { return txtNote; }
        }

        #endregion
    }
}
