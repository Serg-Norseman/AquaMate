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
    public partial class AquariumEditDlg : EditDialog, IAquariumEditorView
    {
        private readonly AquariumEditorPresenter fPresenter;

        public AquariumEditDlg()
        {
            InitializeComponent();

            btnAccept.Image = UIHelper.LoadResourceImage("btn_accept.gif");
            btnCancel.Image = UIHelper.LoadResourceImage("btn_cancel.gif");

            fPresenter = new AquariumEditorPresenter(this);
        }

        public override void SetLocale()
        {
            Text = Localizer.LS(LSID.Aquarium);
            btnAccept.Text = Localizer.LS(LSID.Accept);
            btnCancel.Text = Localizer.LS(LSID.Cancel);

            tabCommon.Text = Localizer.LS(LSID.Common);
            tabTank.Text = Localizer.LS(LSID.Tank);

            lblName.Text = Localizer.LS(LSID.Name);
            lblDesc.Text = Localizer.LS(LSID.Description);

            // deprecated
            //lblStartDate.Text = Localizer.LS(LSID.StartDate);
            //lblStopDate.Text = Localizer.LS(LSID.StopDate);

            lblShape.Text = Localizer.LS(LSID.Shape);
            lblWaterType.Text = Localizer.LS(LSID.WaterType);

            lblVolume.Text = ALData.GetLSuom(LSID.TankVolume, MeasurementType.Volume);
            lblWaterVolume.Text = ALData.GetLSuom(LSID.WaterVolume, MeasurementType.Volume);

            btnTank.Text = Localizer.LS(LSID.Tank) + "...";

            lblUnderfillHeight.Text = ALData.GetLSuom(LSID.UnderfillHeight, MeasurementType.Length);
            lblSoilHeight.Text = ALData.GetLSuom(LSID.SoilHeight, MeasurementType.Length);
            lblSoilVolume.Text = ALData.GetLSuom(LSID.SoilVolume, MeasurementType.Volume);
            lblSoilMass.Text = ALData.GetLSuom(LSID.SoilMass, MeasurementType.Mass);
            lblBrand.Text = Localizer.LS(LSID.Brand);
        }

        public void SetContext(IModel model, Aquarium record)
        {
            fPresenter.SetContext(model, record);
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            DialogResult = fPresenter.ApplyChanges() ? DialogResult.OK : DialogResult.None;
        }

        private void cmbShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            fPresenter.RefreshProps();
        }

        private void txtValue_TextChanged(object sender, EventArgs e)
        {
            fPresenter.RecalcValues();
        }

        private void btnTank_Click(object sender, EventArgs e)
        {
            fPresenter.EditTank();
        }

        #region View interface implementation

        TextBox IAquariumEditorView.NameField
        {
            get { return txtName; }
        }

        ComboBox IAquariumEditorView.BrandCombo
        {
            get { return cmbBrand; }
        }

        TextBox IAquariumEditorView.DescriptionField
        {
            get { return txtDesc; }
        }

        ComboBox IAquariumEditorView.ShapeCombo
        {
            get { return cmbShape; }
        }

        ComboBox IAquariumEditorView.WaterTypeCombo
        {
            get { return cmbWaterType; }
        }

        /*DateTimePicker IAquariumEditorView.StartDateField
        {
            get { return dtpStartDate; } // deprecated
        }

        DateTimePicker IAquariumEditorView.StopDateField
        {
            get { return dtpStopDate; } // deprecated
        }*/

        TextBox IAquariumEditorView.TankVolumeField
        {
            get { return txtTankVolume; }
        }

        TextBox IAquariumEditorView.UnderfillHeightField
        {
            get { return txtUnderfillHeight; }
        }

        TextBox IAquariumEditorView.SoilHeightField
        {
            get { return txtSoilHeight; }
        }

        PropertyGrid IAquariumEditorView.PropsGrid
        {
            get { return pgProps; }
        }

        TextBox IAquariumEditorView.WaterVolumeField
        {
            get { return txtWaterVolume; }
        }

        TextBox IAquariumEditorView.SoilVolumeField
        {
            get { return txtSoilVolume; }
        }

        TextBox IAquariumEditorView.SoilMassField
        {
            get { return txtSoilMass; }
        }

        #endregion
    }
}
