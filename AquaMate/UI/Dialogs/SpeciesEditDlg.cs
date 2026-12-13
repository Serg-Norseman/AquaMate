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
    public partial class SpeciesEditDlg : EditDialog, ISpeciesEditorView
    {
        private readonly SpeciesEditorPresenter fPresenter;

        public SpeciesEditDlg()
        {
            InitializeComponent();

            btnAccept.Image = UIHelper.LoadResourceImage("btn_accept.gif");
            btnCancel.Image = UIHelper.LoadResourceImage("btn_cancel.gif");

            fPresenter = new SpeciesEditorPresenter(this);
        }

        public override void SetLocale()
        {
            Text = Localizer.LS(LSID.SpeciesS);
            btnAccept.Text = Localizer.LS(LSID.Accept);
            btnCancel.Text = Localizer.LS(LSID.Cancel);

            lblName.Text = Localizer.LS(LSID.Name);
            lblDesc.Text = Localizer.LS(LSID.Description);
            lblType.Text = Localizer.LS(LSID.Type);
            lblScientificName.Text = Localizer.LS(LSID.ScientificName);
            lblFamily.Text = Localizer.LS(LSID.BioFamily);

            /*tabFish.Text = Localizer.LS(LSID.Fish);
            tabInvertebrate.Text = Localizer.LS(LSID.Invertebrate);
            tabPlant.Text = Localizer.LS(LSID.Plant);
            tabCoral.Text = Localizer.LS(LSID.Coral);*/

            lblAdultSize.Text = Localizer.LS(LSID.AdultSize);
            lblLifeSpan.Text = Localizer.LS(LSID.LifeSpan);
            lblSwimLevel.Text = Localizer.LS(LSID.SwimLevel);
            lblDistribution.Text = Localizer.LS(LSID.Distribution);
            lblHabitat.Text = Localizer.LS(LSID.Habitat);
            lblCareLevel.Text = Localizer.LS(LSID.CareLevel);
            lblTemperament.Text = Localizer.LS(LSID.Temperament);
        }

        public void SetContext(IModel model, Species record)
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

        TextBox ISpeciesEditorView.NameField
        {
            get { return txtName; }
        }

        TextBox ISpeciesEditorView.DescriptionField
        {
            get { return txtDesc; }
        }

        ComboBox ISpeciesEditorView.TypeCombo
        {
            get { return cmbType; }
        }

        TextBox ISpeciesEditorView.ScientificNameField
        {
            get { return txtScientificName; }
        }

        ComboBox ISpeciesEditorView.BioFamilyCombo
        {
            get { return cmbFamily; }
        }

        TextBox ISpeciesEditorView.TempMinField
        {
            get { return txtTempMin; }
        }

        TextBox ISpeciesEditorView.TempMaxField
        {
            get { return txtTempMax; }
        }

        TextBox ISpeciesEditorView.PHMinField
        {
            get { return txtPHMin; }
        }

        TextBox ISpeciesEditorView.PHMaxField
        {
            get { return txtPHMax; }
        }

        TextBox ISpeciesEditorView.GHMinField
        {
            get { return txtGHMin; }
        }

        TextBox ISpeciesEditorView.GHMaxField
        {
            get { return txtGHMax; }
        }

        TextBox ISpeciesEditorView.AdultSizeField
        {
            get { return txtAdultSize; }
        }

        TextBox ISpeciesEditorView.LifeSpanField
        {
            get { return txtLifeSpan; }
        }

        ComboBox ISpeciesEditorView.SwimLevelCombo
        {
            get { return cmbSwimLevel; }
        }

        ComboBox ISpeciesEditorView.DistributionCombo
        {
            get { return cmbDistribution; }
        }

        ComboBox ISpeciesEditorView.HabitatCombo
        {
            get { return cmbHabitat; }
        }

        ComboBox ISpeciesEditorView.CareLevelCombo
        {
            get { return cmbCareLevel; }
        }

        ComboBox ISpeciesEditorView.TemperamentCombo
        {
            get { return cmbTemperament; }
        }

        #endregion
    }
}
