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
using AquaMate.Core.Types;

namespace AquaMate.UI.Dialogs
{
    public partial class InhabitantEditDlg : EditDialog, IInhabitantEditorView
    {
        private readonly InhabitantEditorPresenter fPresenter;

        public InhabitantEditDlg()
        {
            InitializeComponent();

            btnAccept.Image = UIHelper.LoadResourceImage("btn_accept.gif");
            btnCancel.Image = UIHelper.LoadResourceImage("btn_cancel.gif");

            fPresenter = new InhabitantEditorPresenter(this);
        }

        public override void SetLocale()
        {
            Text = Localizer.LS(LSID.Inhabitant);
            btnAccept.Text = Localizer.LS(LSID.Accept);
            btnCancel.Text = Localizer.LS(LSID.Cancel);

            tabCommon.Text = Localizer.LS(LSID.Common);
            tabTransfers.Text = Localizer.LS(LSID.Transfers);

            lblName.Text = Localizer.LS(LSID.Name);
            lblNote.Text = Localizer.LS(LSID.Note);
            lblSpecies.Text = Localizer.LS(LSID.SpeciesS);
            lblSex.Text = Localizer.LS(LSID.Sex);
            lblState.Text = Localizer.LS(LSID.State);
        }

        public void SetContext(IModel model, Inhabitant record)
        {
            fPresenter.SetContext(model, record);
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            DialogResult = fPresenter.ApplyChanges() ? DialogResult.OK : DialogResult.None;
        }

        private void cmbSpecies_SelectedIndexChanged(object sender, EventArgs e)
        {
            fPresenter.ChangeSelectedSpecies();
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 1) {
                var lv = lvTransfers;
                ModelPresenter.FillTransfersLVPreview(lv, fPresenter.Model, fPresenter.Record);
            }
        }

        #region View interface implementation

        ComboBox IInhabitantEditorView.SpeciesCombo
        {
            get { return cmbSpecies; }
        }

        TextBox IInhabitantEditorView.NameField
        {
            get { return txtName; }
        }

        TextBox IInhabitantEditorView.NoteField
        {
            get { return txtNote; }
        }

        Label IInhabitantEditorView.SexLabel
        {
            get { return lblSex; }
        }

        ComboBox IInhabitantEditorView.SexCombo
        {
            get { return cmbSex; }
        }

        ComboBox IInhabitantEditorView.StateCombo
        {
            get { return cmbState; }
        }

        void IInhabitantEditorView.SetImage(ItemType itemType, int itemId)
        {
            imgViewer.SetRecord(fPresenter.Model, fPresenter.Record.Id, itemType);
        }

        #endregion
    }
}
