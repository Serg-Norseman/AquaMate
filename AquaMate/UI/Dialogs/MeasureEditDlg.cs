/*
 *  AquaMate, home aquariums manager.
 *  Copyright (C) 2019-2026 by Sergey V. Zhdanovskih.
 *  
 *  Licensed under the GNU General Public License (GPL) v3.
 *  See LICENSE file in the project root for full license information.
 */

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AquaMate.Core;
using AquaMate.Core.Model;
using AquaMate.Core.Types;
using BSLib.Design.MVP.Controls;

namespace AquaMate.UI.Dialogs
{
    public partial class MeasureEditDlg : EditDialog, IMeasureEditorView
    {
        private readonly MeasureEditorPresenter fPresenter;

        public MeasureEditDlg()
        {
            InitializeComponent();

            btnAccept.Image = UIHelper.LoadResourceImage("btn_accept.gif");
            btnCancel.Image = UIHelper.LoadResourceImage("btn_cancel.gif");

            fPresenter = new MeasureEditorPresenter(this);
        }

        public override void SetLocale()
        {
            Text = Localizer.LS(LSID.Measure);
            btnAccept.Text = Localizer.LS(LSID.Accept);
            btnCancel.Text = Localizer.LS(LSID.Cancel);

            lblAquarium.Text = Localizer.LS(LSID.Aquarium);
            lblTimestamp.Text = Localizer.LS(LSID.Timestamp);
            lblTemperature.Text = ALData.GetLSuom(LSID.Temperature, MeasurementType.Temperature);
        }

        public void SetContext(IModel model, Measure record)
        {
            fPresenter.SetContext(model, record);
        }

        public override void SetParameters(Dictionary<string, object> parameters)
        {
            if (parameters == null || parameters.Count <= 0)
                return;

            foreach (KeyValuePair<string, object> param in parameters) {
                double? paramVal = (double?)param.Value;
                string strVal = paramVal.HasValue ? paramVal.Value.ToString() : "-";

                switch (param.Key) {
                    case "NO3":
                        txtNO3.Text = strVal;
                        break;
                    case "NO2":
                        txtNO2.Text = strVal;
                        break;
                    case "GH":
                        txtGH.Text = strVal;
                        break;
                    case "KH":
                        txtKH.Text = strVal;
                        break;
                    case "PH":
                        txtPH.Text = strVal;
                        break;
                    case "PO4":
                        txtPO4.Text = strVal;
                        break;
                    case "NH3/4":
                        txtNHtot.Text = strVal;
                        break;
                }
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            DialogResult = fPresenter.ApplyChanges() ? DialogResult.OK : DialogResult.None;
        }

        private void btnCalcCO2_Click(object sender, EventArgs e)
        {
            fPresenter.CalcCO2();
        }

        private void btnCalcNH3_Click(object sender, EventArgs e)
        {
            fPresenter.CalcNH3();
        }

        private void btnCalcNH4_Click(object sender, EventArgs e)
        {
            fPresenter.CalcNH4();
        }

        #region View interface implementation

        IComboBox IMeasureEditorView.AquariumCombo
        {
            get { return GetControlHandler<IComboBox>(cmbAquarium); }
        }

        IDateTimeBox IMeasureEditorView.TimestampField
        {
            get { return GetControlHandler<IDateTimeBox>(dtpTimestamp); }
        }

        ITextBox IMeasureEditorView.TemperatureField
        {
            get { return GetControlHandler<ITextBox>(txtTemperature); }
        }

        ITextBox IMeasureEditorView.NO3Field
        {
            get { return GetControlHandler<ITextBox>(txtNO3); }
        }

        ITextBox IMeasureEditorView.NO2Field
        {
            get { return GetControlHandler<ITextBox>(txtNO2); }
        }

        ITextBox IMeasureEditorView.GHField
        {
            get { return GetControlHandler<ITextBox>(txtGH); }
        }

        ITextBox IMeasureEditorView.KHField
        {
            get { return GetControlHandler<ITextBox>(txtKH); }
        }

        ITextBox IMeasureEditorView.PHField
        {
            get { return GetControlHandler<ITextBox>(txtPH); }
        }

        ITextBox IMeasureEditorView.Cl2Field
        {
            get { return GetControlHandler<ITextBox>(txtCl2); }
        }

        ITextBox IMeasureEditorView.CO2Field
        {
            get { return GetControlHandler<ITextBox>(txtCO2); }
        }

        ITextBox IMeasureEditorView.NHField
        {
            get { return GetControlHandler<ITextBox>(txtNHtot); }
        }

        ITextBox IMeasureEditorView.NH3Field
        {
            get { return GetControlHandler<ITextBox>(txtNH3); }
        }

        ITextBox IMeasureEditorView.NH4Field
        {
            get { return GetControlHandler<ITextBox>(txtNH4); }
        }

        ITextBox IMeasureEditorView.PO4Field
        {
            get { return GetControlHandler<ITextBox>(txtPO4); }
        }

        #endregion
    }
}
